using UnityEngine;
using System.Collections;
using VGent;
using SimpleStateMachine;

namespace BehaviorDesigner.Runtime.Tasks
{
    public class DoAction : Action
    {
        protected ActionManager actionManager;
        protected StateMachine.ExecutionStatus executer;
        public ActionTargetOutputNodeBase[] nodes = new ActionTargetOutputNodeBase[] { };
        protected Body body;
        
        protected float spring = 1.0f;
        protected float damper = 1.0f;
        public float speed;
        private float duration;


        protected TactileSensor tactileSensor;

        protected bool col;

        protected enum Status
        {
            BeforeMove,
            doing,
            End
        }
        protected Status nowStatus;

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
            tactileSensor = GameObject.Find("GoalManager").GetComponent<TactileSensor>();
            executer = new StateMachine.ExecutionStatus();
            body = GameObject.Find("ActionManager").GetComponent<ActionManager>().body;
            ResetStatus();
        }

        public override TaskStatus OnUpdate()
        {
            if (nowStatus == Status.BeforeMove)
            {
                // モーションスタート
                Debug.Log("Start " + FriendlyName);
                SimpleStateMachine.StateMachine stateMachine = new SimpleStateMachine.StateMachine();
                ActionStateMachine astateMachine = stateMachine as ActionStateMachine;
                if (nodes != null && body != null) {
                    // 設定された動作を全て実行する
                    // その中で一番時間がかかる動作分待つ
                    float max_duration = 0;
                    foreach (var actionTarget in nodes) {
                        if (actionTarget == null) continue;

                        SubMovement subMoveMent = actionTarget.GetActionTarget().ActionWithBoneController
                            (speed, body, spring: spring, damper: damper, useOuterSpringDamper: false).Item1.Item1;
                        
                        duration = Vector3.Distance(subMoveMent.p0, subMoveMent.p1) / speed;
                        if (duration > max_duration)
                        {
                            max_duration = duration;
                        }
                    }
                    StartCoroutine(WaitActionEnd(max_duration));
                    nowStatus = Status.doing;
                }
            }
            else if (nowStatus == Status.End)
            {
                // Debug.Log(Time.time);
                // モーション終了
                return TaskStatus.Success;  // 成功を返し次に進む
            }

            // 何かにぶつかったら失敗
            if (tactileSensor.CheckRightHandCollide().Count > 0)
            {
                return TaskStatus.Failure;  // 失敗を返し上に戻る
            }

            return TaskStatus.Running;      // 動作中を返し続行する
        }

        // 動作が複数選ばれていたら、一番早いものに従う
        private IEnumerator WaitActionEnd (float waitTime)
        {
            // 次の動作の開始基準に応じて次の動作に移るまでの時間を決める
            if (nextReference == START_REFERENCE.PRE_END)
            {
                yield return new WaitForSeconds(waitTime + nextStartTime);
            }
            else
            {
                yield return new WaitForSeconds(nextStartTime);
            }
            nowStatus = Status.End;
        }

        public virtual void ResetStatus ()
        {
            // Debug.Log("Reset " + FriendlyName);
            col = false;
            nowStatus = (int) Status.BeforeMove;
        }
    }
}