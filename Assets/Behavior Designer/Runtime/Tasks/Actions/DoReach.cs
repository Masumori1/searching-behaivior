using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    // nodesにある動作によって目標地点を決める
    public class DoReach : DoAction
    {
        private Transform bodyTransform;
        private Transform rightHandTransform;

        [SerializeField]
        private float destination;

        public enum REACH_DIR
        {
            UP,
            DOWN,
            RIGHT,
            LEFT,
            FORWARD,
            BACK
        }
        [SerializeField]
        private REACH_DIR direction;

        public override void OnAwake()
        {
            base.OnAwake();

            bodyTransform = GameObject.Find("BodyPhysicsModel").transform;
            rightHandTransform = GameObject.Find("RightHandCollider").transform;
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
                        // 設定された動作を全て実行する
                        if (action != null && body != null)
                        {
                            SubMovement subMoveMent = action.GetActionTarget().ActionWithBoneController
                                (speed, body, spring: spring, damper: damper, useOuterSpringDamper: false).Item1.Item1;

                            float duration = Vector3.Distance(subMoveMent.p0, subMoveMent.p1) / speed;
                            actionTime = FindReachTime(subMoveMent.p0, subMoveMent.p1, duration);
                        }
                        nowStatus = STATUS.MOVING;
                        StartCoroutine(WaitAndUpdateStatus(actionTime));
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
            switch (direction)
            {
                case REACH_DIR.UP:
                    dir = bodyTransform.up;
                    break;

                case REACH_DIR.DOWN:
                    dir = bodyTransform.up;
                    break;

                case REACH_DIR.RIGHT:
                    dir = bodyTransform.right;
                    break;

                case REACH_DIR.LEFT:
                    dir = -bodyTransform.right;
                    break;

                case REACH_DIR.FORWARD:
                    dir = bodyTransform.forward;
                    break;

                case REACH_DIR.BACK:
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

            switch (direction)
            {
                case REACH_DIR.UP:
                    return (Vector3.Dot(rightHandPos, bodyTransform.up) > destination);

                case REACH_DIR.DOWN:
                    return (Vector3.Dot(rightHandPos, bodyTransform.up) < destination);

                case REACH_DIR.RIGHT:
                    return (Vector3.Dot(rightHandPos, bodyTransform.right) > destination);

                case REACH_DIR.LEFT:
                    return (Vector3.Dot(rightHandPos, bodyTransform.right) < -destination);

                case REACH_DIR.FORWARD:
                    return (Vector3.Dot(rightHandPos, bodyTransform.forward) > destination);

                case REACH_DIR.BACK:
                    return (Vector3.Dot(rightHandPos, bodyTransform.forward) < -destination);

                default:
                    return false;
            }
        }
    }
}