using UnityEngine;
using System.Collections;

namespace BehaviorDesigner.Runtime.Tasks
{
    using System.Collections.Generic;
    [TaskDescription("The sequence task is similar to an \"and\" operation. It will return failure as soon as one of its child tasks return failure. " +
                     "If a child task returns success then it will sequentially run the next task. If all child tasks return success then it will return success.")]
    [TaskIcon("{SkinColor}SequenceIcon.png")]
    public class OverlappingSequence : MyComposite, NodeInterface
    {
        // The index of the child that is currently running or is about to run.
        private int currentChildIndex;
        // The task status of the last child ran.
        private TaskStatus[] executionStatus;

        private NodeInterface[] actionChildlen;

        private bool ifWatch = false;

        private Coroutine updateCoroutine;
        private bool ifActionFailure = false;


        public override void OnAwake()
        {
            executionStatus = new TaskStatus[children.Count];
            base.OnAwake();

            // 子ノードにNodeInterfaceがあれば取得する
            actionChildlen = new NodeInterface[children.Count];
            for (int i = 0; i < children.Count; i++)
            {
                if (children[i] is NodeInterface)
                {
                    actionChildlen[i] = (NodeInterface) children[i];
                }
                else
                {
                    Debug.Log((i+1).ToString() + "番目の子ノードがNodeInterfaceを継承していない");
                }
            }
        }

        public override void OnStart ()
        {
            base.OnStart();
            // 毎フレームOnUpdate関数を呼ぶコルーチンを開始
            StartCoroutine("CallOnUpdatePerFlame");
        }


        public override TaskStatus OnUpdate()
        {
            // currentChildIndexを元に次の子ノードを始めるべきか調べる
            if (currentChildIndex + 1 >= children.Count)
            {
                return TaskStatus.Running;
            }
            if (ifWatch)
            {
                if (actionChildlen[currentChildIndex].Duration()  < -actionChildlen[currentChildIndex + 1].StartTime())
                {
                    OnChildExecuted(currentChildIndex, TaskStatus.Running);
                }
            }
            return TaskStatus.Running;
        }

        public override void OnChildStarted(int childIndex)
        {
            executionStatus[childIndex] = TaskStatus.Running;
            if (currentChildIndex + 1 < executionStatus.Length)
            {
                if (actionChildlen[currentChildIndex + 1].StartTime() < 0)
                {
                    ifWatch = true;
                }
                else
                {
                    ifWatch = false;
                }
            }
        }

        public override bool CanRunParallelChildren()
        {
            // This task can run parallel children.
            return true;
        }

        public override int CurrentChildIndex()
        {
            return currentChildIndex;
        }

        public override bool CanExecute()
        {
            if (currentChildIndex < children.Count)
            {
                // 今のノードが子ノードに収まっているならOK
                return true;
            }
            else
            {
                // 動作が全て終了したらおしまい
                if (TaskStatus.Inactive == executionStatus[executionStatus.Length-1])
                {
                    ResetStatus();
                }
                return false;
            }
        }


        public override void OnChildExecuted(int childIndex, TaskStatus childStatus)
        {
            // 子ノードの１つでも失敗していれば子ノードをリセットしてやり直す
            if (ifActionFailure)
            {
                ifActionFailure = false;
                ResetStatus();
                currentChildIndex = 0;
            }
            else
            {
                executionStatus[childIndex] = childStatus;
                // 次の子ノードが実行していなければ実行する
                if (childIndex == currentChildIndex && childStatus != TaskStatus.Failure)
                {
                    currentChildIndex++;
                    if (currentChildIndex < executionStatus.Length)
                    {
                        // executionStatus[currentChildIndex] = TaskStatus.Running;
                    }
                }
            }
        }

        public override TaskStatus OverrideStatus(TaskStatus status)
        {
            // 子ノードの中に失敗したものがあれば失敗、実行中のものがあれば実行中、全て成功なら成功と返す
            bool childrenComplete = true;
            for (int i = 0; i < executionStatus.Length; ++i)
            {
                if (executionStatus[i] == TaskStatus.Running)
                {
                    childrenComplete = false;
                }
                else if (executionStatus[i] == TaskStatus.Failure)
                {
                    return TaskStatus.Failure;
                }
            }
            return (childrenComplete ? TaskStatus.Success : TaskStatus.Running);
        }


        public override void OnEnd()
        {
            base.OnEnd();
            StopCoroutine("CallOnUpdatePerFlame");
            bool keep = false;
            // All of the children have run. Reset the variables back to their starting values.
            for (int i = 0; i < executionStatus.Length; ++i)
            {
                if (executionStatus[i] == TaskStatus.Running || executionStatus[i] == TaskStatus.Failure)
                {
                    keep = true;
                }
            }
            ResetStatus();
            if (!keep)
            {
                currentChildIndex = 0;
            }
        }

        private IEnumerator CallOnUpdatePerFlame ()
        {
            while (true)
            {
                yield return null;
                OnUpdate();
            }
        }

        public void SendActionFailure ()
        {
            ifActionFailure = true;
        }

        public float Duration()
        {
            return float.MaxValue;
        }

        public float StartTime()
        {
            return 0;
        }

        public void ResetStatus()
        {
            for (int j = 0; j < executionStatus.Length; j++)
            {
                executionStatus[j] = TaskStatus.Inactive;
                actionChildlen[j].ResetStatus();
            }
        }
    }
}