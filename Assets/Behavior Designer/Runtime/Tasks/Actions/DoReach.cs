using UnityEngine;
using VGent;
using SimpleStateMachine;

namespace BehaviorDesigner.Runtime.Tasks
{
    // nodesにある動作によって目標地点を決める
    public class DoReach : DoAction
    {
        private Transform bodyTransform;
        private Transform rightHandTransform;

        [SerializeField]
        private float destination;
        private string actionName;

        public override void OnAwake()
        {
            base.OnAwake();

            bodyTransform = GameObject.Find("BodyPhysicsModel").transform;
            rightHandTransform = GameObject.Find("RightHandCollider").transform;
            actionName = nodes[0].name;
        }

        public override TaskStatus OnUpdate()
        {
            // 動作は終わっているのに目的地に到達していないので失敗を返す
            if (nowStatus == STATUS.AFTER_MOVE)
            {
                return TaskStatus.Failure;
            }

            if (IfAchieved())
            {
                // 目的地に到達した場合
                return TaskStatus.Success;
            }
            else
            {
                // 目的地に到達していない場合
                switch (nowStatus)
                {
                    case STATUS.BEFORE_MOVE:
                        // 動作にかかりそうな時間を求めながら動作を始める
                        Debug.Log("Start " + FriendlyName);
                        SimpleStateMachine.StateMachine stateMachine = new SimpleStateMachine.StateMachine();
                        ActionStateMachine astateMachine = stateMachine as ActionStateMachine;
                        if (nodes != null && body != null)
                        {
                            // 設定された動作を全て実行する
                            // その中で一番時間がかかる動作分待つ
                            actionTime = 0f;
                            foreach (var actionTarget in nodes)
                            {
                                if (actionTarget == null) continue;

                                SubMovement subMoveMent = actionTarget.GetActionTarget().ActionWithBoneController
                                    (speed, body, spring: spring, damper: damper, useOuterSpringDamper: false).Item1.Item1;

                                float duration = Vector3.Distance(subMoveMent.p0, subMoveMent.p1) / speed;
                                duration = FindReachTime(subMoveMent.p0, subMoveMent.p1, duration);
                                if (duration > actionTime)
                                {
                                    actionTime = duration;
                                }
                            }
                            nowStatus = STATUS.MOVING;
                            StartCoroutine(WaitAndUpdateStatus(actionTime));
                        }
                        return TaskStatus.Running;

                    case STATUS.AFTER_MOVE:
                        if (IfAchieved())
                        {
                            return TaskStatus.Success;
                        }
                        else
                        {
                            return TaskStatus.Failure;
                        }

                    default:
                        return base.OnUpdate();
                }
            }
        }

        private float FindReachTime (Vector3 p0, Vector3 p1, float duration)
        {
            Vector3 startPos = p0 - bodyTransform.position;
            Vector3 movePos = p1 - p0;
            Vector3 dir;
            switch (actionName)
            {
                case "UpHand":
                    dir = bodyTransform.up;
                    break;

                case "DownHand":
                    dir = bodyTransform.up;
                    break;

                case "RightHand":
                    dir = bodyTransform.right;
                    break;

                case "LeftHand":
                    dir = -bodyTransform.right;
                    break;

                case "ForwardHand":
                    dir = bodyTransform.forward;
                    break;

                case "BackHand":
                    dir = -bodyTransform.forward;
                    break;

                default:
                    return duration;
            }
            float startLocal = Vector3.Dot(startPos, dir);
            float moveLocal = Vector3.Dot(movePos, dir);
            float movedegree = (destination - startLocal) / moveLocal;
            return movedegree * duration;
        }

        private bool IfAchieved ()
        {
            Vector3 rightHandPos = rightHandTransform.position - bodyTransform.position;

            switch (actionName)
            {
                case "UpHand":
                    return (Vector3.Dot(rightHandPos, bodyTransform.up) > destination);

                case "DownHand":
                    return (Vector3.Dot(rightHandPos, bodyTransform.up) < destination);

                case "RightHand":
                    return (Vector3.Dot(rightHandPos, bodyTransform.right) > destination);

                case "LeftHand":
                    return (Vector3.Dot(rightHandPos, bodyTransform.right) < -destination);

                case "ForwardHand":
                    return (Vector3.Dot(rightHandPos, bodyTransform.forward) > destination);

                case "BackHand":
                    return (Vector3.Dot(rightHandPos, bodyTransform.forward) < -destination);

                default:
                    return false;
            }
        }
    }
}