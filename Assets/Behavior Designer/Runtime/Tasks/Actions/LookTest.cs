using UnityEngine;
using VGent;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskIcon("{SkinColor}InverterIcon.png")]

    public class LookTest : Action, NodeInterface
    {
        [SerializeField]
        MentalObject target;

        // 前の動作の何秒後に行うか指定する
        [SerializeField]
        private float startTime = 0;
        public float StartTime ()
        {
            return startTime;
        }

        private float activeTime = 0;
        public float Duration ()
        {
            return startTime - activeTime;
        }

        private LookController lookController;

        public override void OnAwake()
        {
            base.OnAwake();
            ResetStatus();
            lookController = ((Character)this.Owner.GetVariable("Character").GetValue()).Body.gameObject.GetComponent<LookController>();
        }

        public override TaskStatus OnUpdate()
        {
            if (activeTime >= startTime)
            {
                lookController.target = target;
                return TaskStatus.Success;
            }
            activeTime += Time.deltaTime;
            return TaskStatus.Running;
        }

        public virtual void ResetStatus ()
        {
            // Debug.Log("Reset " + FriendlyName);
            activeTime = 0;
        }
    }
}