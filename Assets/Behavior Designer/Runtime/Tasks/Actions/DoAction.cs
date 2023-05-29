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
        protected static Body body;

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

        // 前ノードからの開始タイミング
        [SerializeField]
        private float startTime = 0;

        public override void OnAwake()
        {
            base.OnAwake();
            actionManager = GameObject.Find("ActionManager").GetComponent<ActionManager>();
            executer = new StateMachine.ExecutionStatus();
            if (body == null)
            {
                body = this.gameObject.GetComponent<Character>().Body;
            }
            if (perceptionObject != null && action != null)
            {
                // 動作対象が指定されていればそれに合わせる
                ActionTargetGraph graph = (ActionTargetGraph)action.graph;
                graph.SetInput<GameObject>(action.name, perceptionObject);
            }
            ResetStatus();
        }

        public override TaskStatus OnUpdate()
        {
            switch (nowStatus)
            {
                case STATUS.BEFORE_WAIT:
                    if (startTime <= 0)
                    {
                        // 開始時間になっているので、状態を更新してもう一度行う
                        nowStatus++;
                        OnUpdate();
                        return TaskStatus.Running;
                    }
                    else
                    {
                        // 開始時間まで待って状態を更新してもらう
                        StartCoroutine(WaitAndUpdateStatus(startTime));
                    }
                    break;

                case STATUS.BEFORE_MOVE:
                    // モーションスタート
                    Debug.Log("Start " + FriendlyName);
                    // SimpleStateMachine.StateMachine stateMachine = new SimpleStateMachine.StateMachine();
                    // ActionStateMachine astateMachine = stateMachine as ActionStateMachine;
                    if (action != null && body != null)
                    {
                        // 設定された動作を実行する
                        SubMovement subMoveMent = action.GetActionTarget().ActionWithBoneController
                            (speed, body, spring: spring, damper: damper, useOuterSpringDamper: false).Item1.Item1;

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
                    // Debug.Log(Time.time);
                    // モーション終了
                    return TaskStatus.Success;  // 成功を返し次に進む
            }


            return TaskStatus.Running;      // 動作中を返し続行する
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

        // 動作開始時間まで待って状態を進める
        protected IEnumerator WaitAndUpdateStatus (float waitTime)
        {
            yield return new WaitForSeconds(waitTime);
            nowStatus++;
        }

        public virtual void ResetStatus ()
        {
            // Debug.Log("Reset " + FriendlyName);
            nowStatus = (int) STATUS.BEFORE_WAIT;
            movingTime = 0f;
        }
    }
}