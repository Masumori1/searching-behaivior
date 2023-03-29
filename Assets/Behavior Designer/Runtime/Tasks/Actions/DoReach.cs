using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
    /*
     * nodesにある動作によって目標地点を決める
     */
    public class DoReach : DoAction
    {
        private Transform bodyTransform;
        private Transform rightHandTransform;

        [SerializeField]
        private float destination;

        public override void OnAwake()
        {
            base.OnAwake();

            bodyTransform = GameObject.Find("BodyPhysicsModel").transform;
            rightHandTransform = GameObject.Find("RightHandCollider").transform;
        }

        public override TaskStatus OnUpdate()
        {
            TaskStatus result;
            Vector3 rightHandPos = rightHandTransform.position - bodyTransform.position;

            // 目標位置を知るためにbaseに頼らず動作を始める
            if (nowStatus == STATUS.BEFORE_MOVE)
            {
                // TODO
                // 動作にかかりそうな時間を求めながら動作を始める
            }

            switch (nodes[0].name)
            {
                case "UpHand":
                    if (Vector3.Dot(rightHandPos, bodyTransform.up) > destination)
                    {
                        // 目的地に到達した場合
                        return TaskStatus.Success;
                    }
                    else
                    {
                        result = base.OnUpdate();
                    }
                    break;

                case "DownHand":
                    if (Vector3.Dot(rightHandPos, bodyTransform.up) < destination)
                    {
                        // 目的地に到達した場合
                        return TaskStatus.Success;
                    }
                    else
                    {
                        result = base.OnUpdate();
                    }
                    break;

                case "RightHand":
                    if (Vector3.Dot(rightHandPos, bodyTransform.right) > destination)
                    {
                        // 目的地に到達した場合
                        return TaskStatus.Success;
                    }
                    else
                    {
                        result = base.OnUpdate();
                    }
                    break;

                case "LeftHand":
                    if (Vector3.Dot(rightHandPos, bodyTransform.right) < -destination)
                    {
                        // 目的地に到達した場合
                        return TaskStatus.Success;
                    }
                    else
                    {
                        result = base.OnUpdate();
                    }
                    break;

                case "ForwardHand":
                    if (Vector3.Dot(rightHandPos, bodyTransform.forward) > destination)
                    {
                        // 目的地に到達した場合
                        return TaskStatus.Success;
                    }
                    else
                    {
                        result = base.OnUpdate();
                    }
                    break;

                case "BackHand":
                    if (Vector3.Dot(rightHandPos, bodyTransform.forward) < -destination)
                    {
                        // 目的地に到達した場合
                        return TaskStatus.Success;
                    }
                    else
                    {
                        result = base.OnUpdate();
                    }
                    break;

                default:
                    result = TaskStatus.Failure;
                    break;
            }

            // 動作は終わっているのに目的地に到達していないので失敗を返す
            if (result == TaskStatus.Success)
            {
                return TaskStatus.Failure;
            }
            else
            {
                return result;
            }
        }
    }
}