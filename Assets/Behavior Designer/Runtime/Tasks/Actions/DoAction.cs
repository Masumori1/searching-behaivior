using UnityEngine;
using System.Collections;
using VGent;
using SimpleStateMachine;

namespace BehaviorDesigner.Runtime.Tasks
{
    public class DoAction : Action, NodeInterface
    {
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

        protected enum STATUS
        {
            BEFORE_WAIT,
            BEFORE_MOVE,
            MOVING,
            AFTER_MOVE
        }
        protected STATUS nowStatus;

        [SerializeField] protected PreCondition[] preConditions;
        public struct PreCondition
        {
            public GameObject target;
            public float belief;
        }
        protected bool actionEnd = false;   // 動作終了したか、親に戻ってもリセットされない
        [SerializeField] protected SharedVariable[] endConditions;      // 終了条件

        // 前ノードからの開始タイミング
        [SerializeField]
        protected float startTime = 0;
        protected float waitTime = 0;

        public override void OnAwake()
        {
            base.OnAwake();
            actionManager = GameObject.Find("ActionManager").GetComponent<ActionManager>();
            executer = new StateMachine.ExecutionStatus();
            character = (Character)this.Owner.GetVariable("Character").GetValue();

            ResetStatus();
        }

        public override void OnStart()
        {
            base.OnStart();
            foreach (DoAction.PreCondition condition in preConditions)
            {
                character.AttentionController.AddList(condition.target, condition.belief);
            }
        }

        public override TaskStatus OnUpdate()
        {
            // 終了条件があり、それを満たしていれば成功とする
            if ((endConditions != null) && endConditions.Length > 0)
            {
                if (IfSatisfyEndConditions())
                {
                    actionManager.QuitAction(action.name);
                    return TaskStatus.Success;
                }
            }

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
                    // 対象位置の調整
                    if (perceptionObject != null && action != null)
                    {
                        // 動作対象が指定されていればそれに合わせる
                        // TargetGraph上で動作対象の名前はperceptionObjectの名前と同じ必要がある
                        ActionTargetGraph graph = (ActionTargetGraph)action.graph;
                        graph.SetInput<Vector3>(perceptionObject.name, character.Memory.GetPos(perceptionObject));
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
                        StartCoroutine(WaitAndUpdateStatus(actionTime));
                    }
                    break;

                case STATUS.MOVING:
                    movingTime += Time.deltaTime;
                    break;

                case STATUS.AFTER_MOVE:
                    // モーション終了
                    actionEnd = true;

                    if (IfSatisfyEndConditions())
                    {
                        // 終了条件が無い、もしくは終了条件を全て満たしていれば成功
                        return TaskStatus.Success;
                    }
                    else
                    {
                        // 終了条件があるが満たされていなければ失敗
                        return TaskStatus.Failure;
                    }
            }


            return TaskStatus.Running;      // 動作中を返し続行する
        }

        public override void OnEnd()
        {
            base.OnStart();
            foreach (DoAction.PreCondition condition in preConditions)
            {
                character.AttentionController.RemoveList(condition.target, condition.belief);
            }
        }

        // 動作の終わるまでにかかる時間を返す
        public virtual float Duration ()
        {
            return actionTime - movingTime;
        }

        public virtual float StartTime ()
        {
            return startTime;
        }

        // waitTime待って状態を進める
        protected IEnumerator WaitAndUpdateStatus (float waitTime)
        {
            yield return new WaitForSeconds(waitTime);
            nowStatus++;
        }

        protected bool IfSatisfyPreConditions ()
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

        protected bool IfSatisfyEndConditions ()
        {
            if (endConditions == null)
            {
                return true;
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

        public virtual void ResetStatus ()
        {
            // Debug.Log("Reset " + FriendlyName);
            nowStatus = (int) STATUS.BEFORE_WAIT;
            waitTime = 0f;
            movingTime = 0f;
        }
    }
}