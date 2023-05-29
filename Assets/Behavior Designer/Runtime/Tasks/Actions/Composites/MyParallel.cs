namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Similar to the sequence task, the parallel task will run each child task until a child task returns failure. " +
                     "The difference is that the parallel task will run all of its children tasks simultaneously versus running each task one at a time. " +
                     "Like the sequence class, the parallel task will return success once all of its children tasks have return success. " +
                     "If one tasks returns failure the parallel task will end all of the child tasks and return failure.")]
    [TaskIcon("{SkinColor}ParallelIcon.png")]
    public class MyParallel : Parallel, NodeInterface
    {
        public float startTime;

        public float Duration ()
        {
            float duration = 0;
            foreach (NodeInterface child in children)
            {
                float temp = child.Duration();
                if (temp > duration)
                {
                    duration = temp;
                }
            }
            return duration;
        }

        public float StartTime ()
        {
            return startTime;
        }

        public void ResetStatus ()
        {
            foreach (NodeInterface child in children)
            {
                child.ResetStatus();
            }
        }
    }
}