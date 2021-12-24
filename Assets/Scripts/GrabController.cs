using VGent;
using UnityEngine;
using static GoalManager;

public class GrabController : AllowCollideController
{
    private bool grabbing;

    override public void Awake()
    {
        base.Awake();

        grabbing = true;
    }

    override public int DoAction(ActionStruct action)
    {
        if (grabbing)
        {
            action.name = "Grab" + action.target.name;
            Debug.Log(action.name);
            if (base.DoAction(action) == 1)
            {
                if (action.target.GetComponent<TargetObject>().Grabed())
                {
                    return 1;
                }

                grabbing = false;
            }
        }
        else
        {
            Debug.Log("MissGrabbing");
            action.name = "GrabMiss" + action.target.name;
            if (base.DoAction(action) == 1)
            {
                return -1;
            }
        }
        return 0;
    }
}
