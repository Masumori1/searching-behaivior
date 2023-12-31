using UnityEngine;
using System.Collections;
using VGent;
using SimpleStateMachine;
using SprCs;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    public class Reflex : Action
    {
        protected ActionManager actionManager;
        protected StateMachine.ExecutionStatus executer;
        protected Character character;

        protected float spring = 1.0f;
        protected float damper = 1.0f;
        [SerializeField] float actionSpeed = 1f;
        protected float actionTime = 1f;
        [SerializeField] protected float actionScale = 1f;
        [SerializeField] protected float confirmationTime = 0.2f;

        protected STATUS nowStatus;
        public enum STATUS
        {
            BEFORE_MOVE,
            MOVING,
            MOVE_END,
            WAIT_AFTER_MOVE,
            END
        }

        [SerializeField] protected ActionTargetOutputNodeBase actionRightHand, actionLeftHand;
        private bool ifRightHandAction, ifLeftHandAction;
        private PHSolidIf rightHand, leftHand;

        protected GameObject colliderObj;

        [SerializeField] private float utility = 0f;

        static protected DispCurrentAction dispActionScript;
        private const string dispScriptName = "DispActionScript";
        private const string dispName = "Reflex";


        public override void OnAwake()
        {
            base.OnAwake();
            actionManager = GameObject.Find("ActionManager").GetComponent<ActionManager>();
            executer = new StateMachine.ExecutionStatus();
            character = (Character)this.Owner.GetVariable("Character").GetValue();
            character.TactileSensor.AddToReflex(this);

            rightHand = character.Body[HumanBodyBones.RightHand].solid.phSolid;
            leftHand = character.Body[HumanBodyBones.LeftHand].solid.phSolid;


            if (dispActionScript == null)
            {
                dispActionScript = (DispCurrentAction)this.Owner.GetVariable(dispScriptName).GetValue();
            }

            ResetStatus();
        }

        public void IfUnexpectedCollideWithHands (List<(PHSolidIf, PHSolidIf, Vector3)> currentForces)
        {
            // すでに反射動作を始めている場合は無視
            if (ifRightHandAction || ifLeftHandAction)
            {
                return;
            }

            // ぶつかった方の手に衝突力に応じた目標位置を指定する
            if (currentForces.Count > 0)
            {
                foreach ((PHSolidIf, PHSolidIf, Vector3) force in currentForces)
                {
                    // Debug.Log(force.Item1.GetName() + " + " + force.Item2.GetName() + " : " + force.Item3);
                    Vec3d nowPosVec3d;
                    ActionTargetGraph graph;
                    if ((force.Item1 == rightHand) && !ifRightHandAction)
                    {
                        nowPosVec3d = rightHand.GetCenterPosition();
                        graph = (ActionTargetGraph)actionRightHand.graph;
                        ifRightHandAction = true;
                    }
                    else if ((force.Item1 == leftHand) && !ifLeftHandAction)
                    {
                        nowPosVec3d = leftHand.GetCenterPosition();
                        graph = (ActionTargetGraph)actionLeftHand.graph;
                        ifLeftHandAction = true;
                    }
                    else
                    {
                        continue;
                    }

                    Vector3 nowPos = new Vector3((float)nowPosVec3d.x, (float)nowPosVec3d.y, (float)nowPosVec3d.z);
                    Vector3 moveVector = force.Item3 * 0.01f * actionScale;
                    graph.SetInput<Vector3>("Target", nowPos + moveVector);
                    actionTime = moveVector.magnitude / actionSpeed;
                    colliderObj = SprBehaviour.GetBehaviour<PHSolidBehaviour>(force.Item2).transform.gameObject;
                    // ぶつかった物体の信念を弱める
                    character.Memory.LowerBelief(colliderObj);
                }

                RaiseUtility();
            }
        }

        // 強い衝撃などでutilityを上げる
        public void RaiseUtility ()
        {
            utility = 100f;
        }

        public override void OnStart()
        {
            // ぶつかった物を見る
            character.AttentionController.SetKeepLookingTarget(colliderObj);
            // 設定された動作を実行する
            if (ifRightHandAction)
            {
                SubMovement subMoveMent = actionRightHand.GetActionTarget().ActionWithBoneController
                    (character.Body, actionTime, spring: spring, damper: damper, useOuterSpringDamper: false).Item1.Item1;
            }
            else if (ifLeftHandAction)
            {
                SubMovement subMoveMent = actionLeftHand.GetActionTarget().ActionWithBoneController
                    (character.Body, actionTime, spring: spring, damper: damper, useOuterSpringDamper: false).Item1.Item1;
            }
            nowStatus = STATUS.MOVING;
            Debug.Log("Start Reflex");
            dispActionScript.StartAction(dispName);
            // 動作分待つ
            StartCoroutine(WaitAndUpdateStatus(actionTime));
        }

        public override TaskStatus OnUpdate()
        {
            switch (nowStatus)
            {
                case STATUS.MOVE_END:
                    nowStatus++;
                    // モーション終了後少し待ってから終了する
                    StartCoroutine(WaitAndUpdateStatus(confirmationTime));
                    break;

                case STATUS.END:
                    return TaskStatus.Success;
            }

            return TaskStatus.Running;      // 動作中を返し続行する
        }

        public override void OnEnd ()
        {
            character.AttentionController.RemoveKeepLookingTarget(colliderObj);
            dispActionScript.EndAction(dispName);
            ResetStatus();
        }

        // waitTime待って状態を進める
        protected IEnumerator WaitAndUpdateStatus (float waitTime)
        {
            yield return new WaitForSeconds(waitTime);
            nowStatus++;
        }

        public override float GetUtility ()
        {
            return utility;
        }

        public virtual void ResetStatus ()
        {
            utility = -1f;
            ifRightHandAction = false;
            ifLeftHandAction = false;
            nowStatus = STATUS.BEFORE_MOVE;
        }
    }
}