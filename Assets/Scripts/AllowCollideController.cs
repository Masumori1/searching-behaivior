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
            if (action.name != null)
            {
                Debug.Log(action.name + ", Judge : " + judge);
            }
            else
            {
                Debug.Log(", Judge : " + judge);
            }
            List<GameObject> collisions = tactileSensor.CheckRightHandCollide();
            foreach (GameObject collision in collisions)
            {
                Debug.Log(collision.name);
                if (action.allowCollide.IndexOf(collision) >= 0)
                {
                    Debug.Log(collision.name);
                    judge = 0;
                    doing = true;
                }
                else
                {
                    judge = -1;
                    doing = false;
                    break;
                }
            }
        }
        return judge;
    }
}
