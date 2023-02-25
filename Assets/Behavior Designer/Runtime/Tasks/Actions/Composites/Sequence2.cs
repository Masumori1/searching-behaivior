namespace BehaviorDesigner.Runtime.Tasks
{
    using System.Collections.Generic;
    [TaskDescription("The sequence task is similar to an \"and\" operation. It will return failure as soon as one of its child tasks return failure. " +
                     "If a child task returns success then it will sequentially run the next task. If all child tasks return success then it will return success.")]
    [TaskIcon("{SkinColor}SequenceIcon.png")]
    public class Sequence2 : Composite
    {
        // The index of the child that is currently running or is about to run.
        private int currentChildIndex = 0;
        // The task status of the last child ran.
        private TaskStatus executionStatus = TaskStatus.Inactive;

        private List<DoAction> actionChildlen;
        
        public override void OnAwake()
        {
            base.OnAwake();
            
            // 子ノードにDoActionノードがあればそれの開始時間と開始基準を取得する
            float[] childrenStartTime; 
            childrenStartTime = new float[children.Count];
            DoAction.START_REFERENCE[] childrenStartReference; 
            childrenStartReference = new DoAction.START_REFERENCE[children.Count];
            int nextMoveID = children.Count;
            actionChildlen = new List<DoAction>();
            for (int i = (children.Count-1); i >= 0; i--)
            {
                if (children[i] is DoAction)
                {
                    DoAction childTemp = (DoAction) children[i];
                    actionChildlen.Add(childTemp);
                    childrenStartTime[i] = childTemp.StartTime;
                    childrenStartReference[i] = childTemp.StartReference;
                    // 次の動作があればそれの開始時間を登録しておく
                    if (nextMoveID < children.Count)
                    {
                        childTemp.NextStartTime = childrenStartTime[nextMoveID];
                        childTemp.NextReference = childrenStartReference[nextMoveID];
                    }
                    else
                    {
                        childTemp.NextStartTime = 0f;
                        childTemp.NextReference = DoAction.START_REFERENCE.PRE_END;
                    }
                    nextMoveID = i;
                }
            }
        }


        public override int CurrentChildIndex()
        {
            return currentChildIndex;
        }

        public override bool CanExecute()
        {
            if (currentChildIndex < children.Count && executionStatus != TaskStatus.Failure)
            {
                // 子ノードが成功したら次の動作に進む
                return true;
            }
            else
            {
                // 動作が全て終了したらおしまい
                if (currentChildIndex >= children.Count)
                {
                    // 子ノード全て動作前に戻しておく(やり直しができるよう)
                    foreach (DoAction child in actionChildlen)
                    {
                        child.ResetStatus();
                    }
                    return false;
                }
                // 子ノードが失敗した時
                if (executionStatus == TaskStatus.Failure)
                {
                    // TODO
                    // 手を引く動作の後、動作を最初からやり直す
                    // 子ノード全て動作前に戻しておく(やり直しができるよう)
                    foreach (DoAction child in actionChildlen)
                    {
                        child.ResetStatus();
                    }
                    executionStatus = TaskStatus.Inactive;
                    currentChildIndex = 0;
                    return true;
                }
                return false;
            }
        }

        public override void OnChildExecuted(TaskStatus childStatus)
        {
            // Increase the child index and update the execution status after a child has finished running.
            currentChildIndex++;
            executionStatus = childStatus;
        }

        public override void OnConditionalAbort(int childIndex)
        {
            // Set the current child index to the index that caused the abort
            currentChildIndex = childIndex;
            executionStatus = TaskStatus.Inactive;
        }

        public override void OnEnd()
        {
            // All of the children have run. Reset the variables back to their starting values.
            executionStatus = TaskStatus.Inactive;
            currentChildIndex = 0;
        }
    }
}