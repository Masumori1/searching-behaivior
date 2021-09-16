using VGent;
using UnityEngine;
using static GoalManager;

public class GrabController : BaseController
{
    private bool grabbing;

    public void Awake()
    {
        // 次の３行はBaseControllerのもの
        actionManager = GameObject.Find("ActionManager").GetComponent<ActionManager>();
        col = false;
        doing = false;

        grabbing = true;
    }

    override public int DoAction(ActionStruct action)
    {
        if (grabbing)
        {
            action.name = "Grab" + action.target.name;
            if (base.DoAction(action) == 1)
            {
                if (GameObject.Find(action.target.name).GetComponent<TargetObject>().Grabed())
                {
                    return 1;
                }

                grabbing = false;
            }
        }
        else
        {
            action.name = "GrabMiss" + action.target.name;
            if (base.DoAction(action) == 1)
            {
                return -1;
            }
        }
        return 0;
    }
}
