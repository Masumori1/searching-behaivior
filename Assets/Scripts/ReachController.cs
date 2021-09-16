using VGent;
using UnityEngine;
using static GoalManager;

public class ReachController : BaseController
{
    private Transform bodyTransform;
    private Transform rightHandTransform;

    public void Awake()
    {
        // 次の３行はBaseControllerのもの
        actionManager = GameObject.Find("ActionManager").GetComponent<ActionManager>();
        col = false;
        doing = false;

        bodyTransform = GameObject.Find("BodyPhysicsModel").transform;
        rightHandTransform = transform.parent.transform;
    }

    // 体の位置と向きに合わせた目標位置に手を持っていく
    public override int DoAction(ActionStruct action)
    {
        int judge = 0;
        Vector3 rightHandPos = rightHandTransform.position - bodyTransform.position;

        switch (action.name)
        {
            case "UpHand":
                if ((bodyTransform.up * action.destination).magnitude
                    > (rightHandPos * Mathf.Cos(Vector3.Angle(rightHandPos, bodyTransform.up))).magnitude)
                {
                    judge = base.DoAction(action);
                }
                else // 目的地に到達して場合
                {
                    return 1;
                }
                break;

            case "DownHand":
                if ((bodyTransform.up * action.destination).magnitude
                    < (rightHandPos * Mathf.Cos(Vector3.Angle(rightHandPos, bodyTransform.up))).magnitude)
                {
                    judge = base.DoAction(action);
                }
                else
                {
                    return 1;
                }
                break;

            case "RightHand":
                if ((bodyTransform.right * action.destination).magnitude
                    > (rightHandPos * Mathf.Cos(Vector3.Angle(rightHandPos, bodyTransform.right))).magnitude)
                {
                    judge = base.DoAction(action);
                }
                else
                {
                    return 1;
                }
                break;

            case "LeftHand":
                if ((bodyTransform.right * action.destination).magnitude
                    < (rightHandPos * Mathf.Cos(Vector3.Angle(rightHandPos, bodyTransform.right))).magnitude)
                {
                    judge = base.DoAction(action);
                }
                else
                {
                    return 1;
                }
                break;

            case "ForwardHand":
                if ((bodyTransform.forward * action.destination).magnitude
                    > (rightHandPos * Mathf.Cos(Vector3.Angle(rightHandPos, bodyTransform.forward))).magnitude)
                {
                    judge = base.DoAction(action);
                }
                else
                {
                    return 1;
                }
                break;

            case "BackHand":
                if ((bodyTransform.forward * action.destination).magnitude
                    < (rightHandPos * Mathf.Cos(Vector3.Angle(rightHandPos, bodyTransform.forward))).magnitude)
                {
                    judge = base.DoAction(action);
                }
                else
                {
                    return 1;
                }
                break;

            default:
                judge = -1;
                break;
        }

        // 動作は終わっているのに目的地に到達していないので失敗を返す
        if (judge == 1)
        {
            return -1;
        }
        else
        {
            return judge;
        }
    }
}
