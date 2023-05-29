using UnityEngine;
using System.Collections;
using VGent;
using SimpleStateMachine;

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
            return startTime + lookingTIme - activeTime;
        }

        private LookController lookController;

        private float lookingTIme = 1f;

        private enum Status
        {
            INIT,
            WAIT,
            LOOKING,
            LOOKED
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
            if (nowStatus == Status.LOOKED)
            {
                return TaskStatus.Success;
            }
            else if (nowStatus == Status.INIT)
            {
                // 見るためのコルーチン始める
                StartCoroutine(WaitAndLook());
            }
            activeTime += Time.deltaTime;
            return TaskStatus.Running;
        }

        private IEnumerator WaitAndLook ()
        {
            nowStatus = Status.WAIT;
            yield return new WaitForSeconds(startTime);
            lookController.target = target;
            nowStatus = Status.LOOKING;
            yield return new WaitForSeconds(lookingTIme);
            nowStatus = Status.LOOKED;
        }

        public virtual void ResetStatus ()
        {
            // Debug.Log("Reset " + FriendlyName);
            nowStatus = Status.INIT;
            activeTime = 0;
        }
    }
}