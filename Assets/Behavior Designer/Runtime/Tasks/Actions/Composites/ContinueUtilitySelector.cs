using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("1つ目の子以外が順に成功するまで優先度順で子を実行する")]
    [TaskIcon("{SkinColor}UtilitySelectorIcon.png")]
    public class ContinueUtilitySelector : Composite
    {
        // The index of the child that is currently running or is about to run.
        private int currentChildIndex = 1;
        // The highest utility value
        private float highestUtility;
        // The task status of the last child ran.
        private TaskStatus executionStatus = TaskStatus.Inactive;
        // Is the task being reevaluated?
        private bool reevaluating;
        // A list of children that can execute.
        private List<int> availableChildren = new List<int>();
        private int prevChildIndex;

        public override void OnStart()
        {
            highestUtility = float.MinValue;

            // Loop through each child task and determine its utility. The task with the highest utility will run first.
            availableChildren.Clear();
            for (int i = 0; i < children.Count; ++i) {
                float utility = children[i].GetUtility();
                if (utility > highestUtility) {
                    highestUtility = utility;
                    currentChildIndex = i;
                }
                availableChildren.Add(i);
            }
        }

        public override int CurrentChildIndex()
        {
            // The currentChildIndex is the task with the highest utility.
            return currentChildIndex;
        }

        public override void OnChildStarted(int childIndex)
        {
            // The child has started - set the execution status.
            executionStatus = TaskStatus.Running;
        }

        public override bool CanExecute()
        {
            if (currentChildIndex >= children.Count)
            {
                return false;
            }
            return true;
        }

        public override void OnChildExecuted(int childIndex, TaskStatus childStatus)
        {
            if (childStatus != TaskStatus.Inactive && childStatus != TaskStatus.Running)
            {
                executionStatus = childStatus;
                // If the execution status is failure then a new task needs to be selected. Remove the current task from the available children
                // and select the next highest utility child.
                if (executionStatus == TaskStatus.Failure) {
                    if (children[0].GetUtility() > 0)
                    {
                        currentChildIndex = 0;
                    }
                }
                else if (childStatus == TaskStatus.Success)
                {
                    if (currentChildIndex == 0)
                    {
                        currentChildIndex = prevChildIndex;
                    }
                    else
                    {
                        currentChildIndex++;
                        executionStatus = childStatus;
                    }
                }
            }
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
            currentChildIndex = 1;
        }

        // The utility selector task is a parallel task to allow the task utility to be reevaluated. The higest utility task will always run.
        public override bool CanRunParallelChildren()
        {
            return true;
        }


        public override TaskStatus OverrideStatus(TaskStatus status)
        {
            return executionStatus;
        }

        // Can reevaluate to allow the task utilities to be rerun.
        public override bool CanReevaluate()
        {
            return true;
        }

        // The behavior tree wants to start reevaluating the tree.
        public override bool OnReevaluationStarted()
        {
            // Cannot reevaluate if the task hasn't even started yet
            if (executionStatus == TaskStatus.Inactive) {
                return false;
            }

            reevaluating = true;
            return true;
        }

        // Determine if a task with a higher utility exists.
        public override void OnReevaluationEnded(TaskStatus status)
        {
            reevaluating = false;

            if (currentChildIndex > 0 && children[0].GetUtility() > 0)
            {
                prevChildIndex = currentChildIndex;
                currentChildIndex = 0;
                BehaviorManager.instance.Interrupt(Owner, children[prevChildIndex], this, TaskStatus.Failure);
                executionStatus = TaskStatus.Inactive;
            }
            else if (executionStatus == TaskStatus.Success)
            {
                if (currentChildIndex == 0)
                {
                    currentChildIndex = prevChildIndex;
                    executionStatus = TaskStatus.Inactive;
                }
            }
        }
    }
}