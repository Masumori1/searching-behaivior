using UnityEngine;
using System.Collections;
using VGent;
using SimpleStateMachine;
using SprCs;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    /*
     * 動作終了時の処理や判断を継承先に任せた基本クラス
     * 終了条件によって動作のスキップ判定はする
     */
    public class DoBase : Action, NodeInterface
    {
        protected ParentTask parent;
        public ParentTask Parent
        {
            set { parent = value; }
        }

        protected ActionManager actionManager;
        protected StateMachine.ExecutionStatus executer;
        public ActionTargetOutputNodeBase action;
        public GameObject perceptionObject;
        protected Character character;

        protected float spring = 1.0f;
        protected float damper = 1.0f;
        public float speed = 0.1f;
        protected float actionTime;
        protected float movingTime = 0;

        public enum STATUS
        {
            BEFORE_WAIT,
            BEFORE_MOVE,
            MOVING,
            AFTER_MOVE
        }
        protected STATUS nowStatus;

        [SerializeField] protected PreCondition[] preConditions;
        private List<PreCondition> parentPreConditions;     // 数が最初把握できないためリスト
        public struct PreCondition
        {
            public GameObject target;
            public float belief;
        }
        protected bool actionEnd = false;   // 動作終了したかどうか、親に戻ってもリセットされない
                                            // この動作前/中/後のいつ反射などの割り込みがあっても問題ない仕様
                                            // trueになったらなりっぱなしなので、繰り返したい動作の場合は繰り返す前にfalseにする
        [SerializeField] protected SharedVariable[] endConditions;      // 終了条件

        // 動作中断
        public enum STOP_MODE
        {
            IMMEDIATELY,
            GRADUALLY
        }
        public STOP_MODE stopMode = STOP_MODE.GRADUALLY;
        private const string stopActionName = "stopAction";
        static protected ActionTargetOutputNodeBase stopAction;
        protected PHSolidBehaviour moveBody;        // actionによって動かされる体の部位

        static protected DispCurrentAction dispActionScript;
        private const string dispScriptName = "DispActionScript";

        // 前ノードからの開始タイミング
        [SerializeField]
        protected float startTime = 0;
        protected float waitTime = 0;

        // 動作目標位置に与える標準的な誤差
        private float actionNormalError = 0.01f;

        [SerializeField] protected List<(FingerController.FINGERS, float)> fingers = new List<(FingerController.FINGERS, float)>();

        private IEnumerator coroutine;

        public override void OnAwake()
        {
            base.OnAwake();
            actionManager = GameObject.Find("ActionManager").GetComponent<ActionManager>();
            executer = new StateMachine.ExecutionStatus();
            character = (Character)this.Owner.GetVariable("Character").GetValue();

            if (stopAction == null)
            {
                stopAction = (ActionTargetOutputNodeBase)this.Owner.GetVariable(stopActionName).GetValue();
            }
            stopAction.boneId = action.boneId;
            moveBody = character.Body[action.boneId].GetComponent<PHSolidBehaviour>();

            if (dispActionScript == null)
            {
                dispActionScript = (DispCurrentAction)this.Owner.GetVariable(dispScriptName).GetValue();
            }

            ResetStatus();
        }

        public override void OnStart()
        {
            base.OnStart();
            // 自分の前提条件を注意モジュールに伝える
            foreach (DoAction.PreCondition condition in preConditions)
            {
                character.AttentionController.AddListForLeaf(condition.target, condition.belief);
            }
        }

        public override TaskStatus OnUpdate()
        {
            switch (nowStatus)
            {
                case STATUS.BEFORE_WAIT:
                    if ((startTime <= 0) || (startTime <= waitTime))
                    {
                        // 開始時間になっているので、状態を更新してもう一度行う
                        nowStatus++;
                        OnUpdate();
                        return TaskStatus.Running;
                    }
                    else
                    {
                        // 開始時間まで待って状態を更新してもらう
                        waitTime += Time.deltaTime;
                    }
                    break;

                case STATUS.BEFORE_MOVE:
                    // 前提条件を満たしていなければ動作は開始しない
                    if (!IfSatisfyPreConditions())
                    {
                        break;
                    }

                    // モーションスタート
                    Debug.Log("Start " + FriendlyName);
                    dispActionScript.StartAction(FriendlyName);
                    character.FingerController.Action(fingers);


                    // 対象位置の調整
                    if (perceptionObject != null && action != null)
                    {
                        // 動作対象が指定されていればそれに合わせる
                        SetGraphPos();
                    }

                    if (action != null && character.Body != null)
                    {
                        // 設定された動作を実行する
                        SubMovement subMoveMent = action.GetActionTarget().ActionWithBoneController
                            (speed, character.Body, spring: spring, damper: damper, useOuterSpringDamper: false).Item1.Item1;
                        actionTime = Vector3.Distance(subMoveMent.p0, subMoveMent.p1) / speed;
                        nowStatus = STATUS.MOVING;
                        movingTime = 0;
                        // 動作分待つ
                        if (coroutine != null)
                        {
                            StopCoroutine(coroutine);
                        }
                        coroutine = WaitAndUpdateStatus(actionTime);
                        StartCoroutine(coroutine);
                    }
                    break;

                case STATUS.MOVING:
                    movingTime += Time.deltaTime;
                    break;

                case STATUS.AFTER_MOVE:
                    // モーション終了
                    actionEnd = true;
                    break;
            }


            return TaskStatus.Running;      // 動作中を返し続行する
        }

        public override void OnEnd()
        {
            dispActionScript.EndAction(FriendlyName);
            ResetStatus();
            foreach (DoAction.PreCondition condition in preConditions)
            {
                character.AttentionController.RemoveList(condition.target, condition.belief);
            }
        }

        // 動作の終わるまでにかかる時間を返す
        public virtual float Duration()
        {
            return actionTime - movingTime;
        }

        public virtual float StartTime()
        {
            return startTime;
        }

        // waitTime待って状態を進める
        protected IEnumerator WaitAndUpdateStatus (float waitTime)
        {
            yield return new WaitForSeconds(waitTime);
            nowStatus++;
        }

        protected bool IfSatisfyPreConditions()
        {
            if (preConditions == null)
            {
                return true;
            }

            for (int i = 0; i < preConditions.Length; i++)
            {
                if (character.Memory.GetBelief(preConditions[i].target) < preConditions[i].belief)
                {
                    return false;
                }
            }
            return true;
        }

        protected bool IfSatisfyEndConditions()
        {
            // 終了条件が無い場合は一度その動作をやったら終了条件を満たすとする
            if ((endConditions == null) || (endConditions.Length == 0))
            {
                if (actionEnd)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

            for (int i = 0; i < endConditions.Length; i++)
            {
                if (!(bool)endConditions[i].GetValue())
                {
                    return false;
                }
            }
            return true;
        }

        public void StopAction()
        {
            ActionTargetGraph graph = (ActionTargetGraph)stopAction.graph;
            Vec3d nowPosVec3d = moveBody.phSolid.GetCenterPosition();
            Vector3 nowPos = new Vector3((float)nowPosVec3d.x, (float)nowPosVec3d.y, (float)nowPosVec3d.z);
            Vec3d nowSpeedVec3d = moveBody.phSolid.GetVelocity();
            Vector3 nowSpeed = new Vector3((float)nowSpeedVec3d.x, (float)nowSpeedVec3d.y, (float)nowSpeedVec3d.z);

            // stopModeに合わせて目標位置を調整して動きを止める
            switch (stopMode)
            {
                case STOP_MODE.IMMEDIATELY:
                    graph.SetInput<Vector3>("Target", nowPos + nowSpeed * 0.01f);
                    SubMovement subMoveMent1 = stopAction.GetActionTarget().ActionWithBoneController
                        (character.Body, 0.000001f, spring: spring, damper: damper, useOuterSpringDamper: false).Item1.Item1;
                    break;

                case STOP_MODE.GRADUALLY:
                    graph.SetInput<Vector3>("Target", nowPos + nowSpeed * 0.2f);
                    SubMovement subMoveMent2 = stopAction.GetActionTarget().ActionWithBoneController
                        (character.Body, nowSpeed.sqrMagnitude * 0.8f, spring: spring, damper: damper, useOuterSpringDamper: false).Item1.Item1;
                    break;
            }
        }

        protected void SetGraphPos()
        {
            // TargetGraph上で動作対象の名前はperceptionObjectの名前と同じ必要がある
            ActionTargetGraph graph = (ActionTargetGraph)action.graph;
            Vector3 actionErrorPos = new Vector3();
            actionErrorPos.x = Random.Range(-actionNormalError, actionNormalError);
            actionErrorPos.y = Random.Range(-actionNormalError, actionNormalError);
            actionErrorPos.z = Random.Range(-actionNormalError, actionNormalError);
            actionErrorPos *= character.ActionErrorRate;
            Vector3 actionTargetPos = character.Memory.GetPos(perceptionObject) + actionErrorPos;
            graph.SetInput<Vector3>(perceptionObject.name, actionTargetPos);
        }

        protected void SendActionFailureToParent()
        {
            OverlappingSequence parentSequence = parent as OverlappingSequence;
            if (parentSequence != null)
            {
                parentSequence.SendActionFailure();
            }
        }

        // 親の前提条件をできるだけルートまでたどって入れる
        protected void SetParentPreConditions()
        {
            parentPreConditions = new List<PreCondition>();
            MyComposite tempParent = (MyComposite)parent;
            while (tempParent != null)
            {
                if (tempParent.PreConditions != null)
                {
                    foreach (PreCondition cond in tempParent.PreConditions)
                    {
                        // 同じオブジェクトが入っていても良いものとする
                        parentPreConditions.Add(cond);
                    }
                }
                tempParent = tempParent.Parent;
            }
        }

        public virtual void ResetStatus()
        {
            // Debug.Log("Reset " + FriendlyName);
            nowStatus = (int)STATUS.BEFORE_WAIT;
            waitTime = 0f;
            movingTime = 0f;
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
            }
        }

        // 動作成功時に行う処理、動作をスキップした場合には使わない
        protected void OnSuccess ()
        {
            // 動作対象があれば信念を強める
            if (perceptionObject != null)
            {
                character.Memory.RaiseBelief(perceptionObject);
            }
        }

        // 動作失敗時に行う処理、反射時には使わない
        protected void OnFailure ()
        {
            // 動作対象があれば信念の弱める
            if (perceptionObject != null)
            {
                character.Memory.LowerBelief(perceptionObject);
            }
            // 動作失敗を親に伝える
            SendActionFailureToParent();
        }
    }
}