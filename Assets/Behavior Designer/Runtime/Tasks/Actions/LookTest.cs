using UnityEngine;
using System.Collections;
using VGent;
using SimpleStateMachine;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskIcon("{SkinColor}InverterIcon.png")]

    public class LookTest : Action
    {
        [SerializeField]
        MentalObject target;

        // 前の動作の何秒後に行うか指定する
        [SerializeField]
        private float startTime = 0;

        private LookController lookController;

        private enum Status
        {
            INIT,
            WAIT,
            LOOK
        }
        Status nowStatus;

        public override void OnAwake()
        {
            base.OnAwake();
            ResetStatus();
            lookController = GameObject.Find("BodyPhysicsModel").GetComponent<LookController>();
        }

        public override TaskStatus OnUpdate()
        {
            // 見たら終わり
            if (nowStatus == Status.LOOK)
            {
                return TaskStatus.Success;
            }
            else if (nowStatus == Status.INIT)
            {
                // 見るためのコルーチン始める
                StartCoroutine(WaitAndLook());
            }
            return TaskStatus.Running;
        }

        private IEnumerator WaitAndLook ()
        {
            nowStatus = Status.WAIT;
            yield return new WaitForSeconds(startTime);
            lookController.target = target;
            nowStatus = Status.LOOK;
        }

        public virtual void ResetStatus ()
        {
            // Debug.Log("Reset " + FriendlyName);
            nowStatus = Status.INIT;
        }
    }
}