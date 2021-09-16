using VGent;
using UnityEngine;
using static GoalManager;

public class RecoveryController : BaseController
{
    public override int DoAction(ActionStruct action)
    {
        action.name = "PullHand";
        action.target = GameObject.Find("BodyPhysicsModel");
        return base.DoAction(action);
    }
}
