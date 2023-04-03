using UnityEngine;
using System.Collections;
using VGent;
using SimpleStateMachine;

namespace BehaviorDesigner.Runtime.Tasks
{
    public class DoAction : Action, DurationInterface
    {
        protected ActionManager actionManager;
        protected StateMachine.ExecutionStatus executer;
        public ActionTargetOutputNodeBase[] nodes = new ActionTargetOutputNodeBase[] { };
        protected Body body;
        
        protected float spring = 1.0f;
        protected float damper = 1.0f;
        public float speed;
        protected float actionTime;

        protected float movingTime = 0;
        protected bool col;

        protected enum STATUS
        {
            BEFORE_WAIT,
            BEFORE_MOVE,
            MOVING,
            AFTER_MOVE
        }
        protected STATUS nowStatus;

        [SerializeField]
        private float startTime = 0;
        public float StartTime
        {
            get { return startTime; }
        }

        public enum START_REFERENCE
        {
            PRE_START,
            PRE_END
        }
        
        [SerializeField]
        private START_REFERENCE startReference = START_REFERENCE.PRE_END;
        public START_REFERENCE StartReference
        {
            get { return startReference; }
        }

        // 次の動作の開始時刻と開始の基準
        private float nextStartTime;
        public float NextStartTime
        {
            set { nextStartTime = value; }
        }
        private START_REFERENCE nextReference;
        public START_REFERENCE NextReference
        {
            set { nextReference = value; }
        }
        

        public override void OnAwake()
        {
            base.OnAwake();
            actionManager = GameObject.Find("ActionManager").GetComponent<ActionManager>();
            executer = new StateMachine.ExecutionStatus();
            body = GameObject.Find("ActionManager").GetComponent<ActionManager>().body;
            ResetStatus();
        }

        public override TaskStatus OnUpdate()
        {
            switch (nowStatus)
            {
                case STATUS.BEFORE_WAIT:
                    if (startTime == 0)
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
                    SimpleStateMachine.StateMachine stateMachine = new SimpleStateMachine.StateMachine();
                    ActionStateMachine astateMachine = stateMachine as ActionStateMachine;
                    if (nodes != null && body != null)
                    {
                        // 設定された動作を全て実行する
                        // その中で一番時間がかかる動作分待つ
                        actionTime = 0f;
                        foreach (var actionTarget in nodes)
                        {
                            if (actionTarget == null) continue;

                            SubMovement subMoveMent = actionTarget.GetActionTarget().ActionWithBoneController
                                (speed, body, spring: spring, damper: damper, useOuterSpringDamper: false).Item1.Item1;

                            float duration = Vector3.Distance(subMoveMent.p0, subMoveMent.p1) / speed;
                            if (duration > actionTime)
                            {
                                actionTime = duration;
                            }
                        }
                        nowStatus = STATUS.MOVING;
                        movingTime = 0;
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

        // 動作開始時間まで待って状態を進める
        protected IEnumerator WaitAndUpdateStatus (float waitTime)
        {
            yield return new WaitForSeconds(waitTime);
            nowStatus++;
        }

        public virtual void ResetStatus ()
        {
            // Debug.Log("Reset " + FriendlyName);
            col = false;
            nowStatus = (int) STATUS.BEFORE_WAIT;
            movingTime = 0f;
        }
    }
}