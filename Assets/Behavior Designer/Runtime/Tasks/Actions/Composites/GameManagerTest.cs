using UnityEngine;
using VGent;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("The sequence task is similar to an \"and\" operation. It will return failure as soon as one of its child tasks return failure. " +
                     "If a child task returns success then it will sequentially run the next task. If all child tasks return success then it will return success.")]
    [TaskIcon("{SkinColor}SequenceIcon.png")]
    public class GameManagerTest : Composite
    {
        // The index of the child that is currently running or is about to run.
        private int currentChildIndex = 0;
        public int currentChildIndexTest = 0;
        public bool changeCurrentChildIndex = false;
        // The task status of the last child ran.
        private TaskStatus executionStatus = TaskStatus.Inactive;
        // ŽÀŒ±—p
        private float startTime;
        private AttentionController attentionController;

        public override int CurrentChildIndex()
        {
            return currentChildIndex;
        }

        public override void OnAwake ()
        {
            currentChildIndex = currentChildIndexTest;
            base.OnAwake();
            Character character = (Character)this.Owner.GetVariable("Character").GetValue();
            attentionController = character.AttentionController;
        }
        public override void OnStart()
        {
            base.OnStart();
            startTime = Time.time;
        }

        public override bool CanExecute()
        {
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
            currentChildIndex = childIndex;
            executionStatus = TaskStatus.Inactive;
        }

        public override void OnEnd()
        {
            executionStatus = TaskStatus.Inactive;
            currentChildIndex = 0;
            Debug.Log("ActionTime : " + (Time.time - startTime));
            attentionController.LogAttentionResult();
        }
    }
}