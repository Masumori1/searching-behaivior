using System.Collections.Generic;
using UnityEngine;
using static GoalManager;

public class AllowCollideController : BaseController
{
    public override void Awake()
    {
        base.Awake();
    }

    override public int DoAction(ActionStruct action)
    {
        int judge = base.DoAction(action);

        if (judge == -1)
        {
            List<GameObject> collisions = tactileSensor.CheckRightHandCollide();
            foreach (GameObject collision in collisions)
            {
                if (action.allowCollide.IndexOf(collision) >= 0)
                {
                    Debug.Log(collision.name);
                    judge = 0;
                    doing = true;
                }
                else
                {
                    Debug.Log(collision.name);
                    judge = -1;
                    doing = false;
                    break;
                }
            }
        }
        return judge;
    }
}
