namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("The sequence task is similar to an \"and\" operation. It will return failure as soon as one of its child tasks return failure. " +
                     "If a child task returns success then it will sequentially run the next task. If all child tasks return success then it will return success.")]
    [TaskIcon("{SkinColor}SequenceIcon.png")]
    public class GameManagerTest : Composite
    {
        // The index of the child that is currently running or is about to run.
        private int currentChildIndex = 0;
        public int currentChildIndexTest = 1;
        public bool changeCurrentChildIndex = false;
        // The task status of the last child ran.
        private TaskStatus executionStatus = TaskStatus.Inactive;

        public override int CurrentChildIndex()
        {
            return currentChildIndex;
        }

        public override void OnAwake ()
        {
            currentChildIndex = currentChildIndexTest;
            base.OnAwake();
        }

        public override bool CanExecute()
        {
            // We can continue to execuate as long as we have children that haven't been executed and no child has returned failure.
            // TODO
            // 今は動作の成功、失敗に拘わらず次に進むけど、ここでどの子オブジェクトを実行するか決めたい
            
            // return currentChildIndex < children.Count && executionStatus != TaskStatus.Failure;
            return currentChildIndex < children.Count;
        }

        public override void OnChildExecuted(TaskStatus childStatus)
        {
            // After a child has finished running.
            if (changeCurrentChildIndex)
            {
                currentChildIndex = currentChildIndexTest;
            }
            else
            {
                currentChildIndex++;
            }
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