using VGent;
using UnityEngine;
using static GoalManager;

public class RecoveryController : BaseController
{
    public GameObject target;

    public override void Awake()
    {
        base.Awake();
        target = GameObject.Find("BodyPhysicsModel");
    }

    override public int DoAction(ActionStruct action)
    {
        action.name = "PullHand";
        action.target = target;
        return base.DoAction(action);
    }
}
