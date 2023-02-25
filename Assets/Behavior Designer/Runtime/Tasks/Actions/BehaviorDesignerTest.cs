using BehaviorDesigner.Runtime;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    public class BehaviorDesignerTest : Action
    {
        public override TaskStatus OnUpdate()
        {
            ExecuteFunction();
            return TaskStatus.Success;
        }

        private void ExecuteFunction ()
        {
            Debug.Log("Debug.Log");
        }
    }
}