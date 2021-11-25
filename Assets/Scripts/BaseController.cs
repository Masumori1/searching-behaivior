using UnityEngine;
using System.Collections.Generic;
using VGent;
using System.Linq;
using static GoalManager;

public class BaseController : MonoBehaviour
{
    protected ActionManager actionManager;
    protected TactileSensor tactileSensor;

    protected bool col;
    public bool doing;

    virtual public void Awake()
    {
        actionManager = GameObject.Find("ActionManager").GetComponent<ActionManager>();
        tactileSensor = GameObject.Find("GoalManager").GetComponent<TactileSensor>();
        col = false;
        doing = false;
    }

    virtual public int DoAction(ActionStruct action)
    {
        if (action.target.transform.childCount > 0)
        {
            action.target = action.target.transform.GetChild(0).gameObject;
        }

        if (!doing && actionManager.CurrentActions.Where(s => s.name == action.name).Count() == 0)
        {
            // モーションスタート
            doing = true;
            actionManager.GetTargetGraph(action.name).SetInput("Target", action.target);
            actionManager.Action(action.name);
        }

        if (doing && actionManager.CurrentActions.Where(s => s.name == action.name).Count() == 0)
        {
            // モーション終了
            doing = false;
            return 1;
        }

        // 何かにぶつかったら失敗
        if (tactileSensor.CheckRightHandCollide().Count > 0)
        {
            doing = false;
            return -1;
        }

        return 0;
    }
}
