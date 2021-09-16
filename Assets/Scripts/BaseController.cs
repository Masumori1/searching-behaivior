using UnityEngine;
using VGent;
using System.Linq;
using static GoalManager;

public class BaseController : MonoBehaviour
{
    protected ActionManager actionManager;

    protected bool col;
    public bool doing;

    public void Awake()
    {
        actionManager = GameObject.Find("ActionManager").GetComponent<ActionManager>();
        col = false;
        doing = false;
    }

    virtual public int DoAction(ActionStruct action)
    {
        try
        {
            action.target = action.target.transform.GetChild(0).gameObject.gameObject;
        }
        catch
        {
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
        if (col)
        {
            doing = false;
            return -1;
        }

        return 0;
    }

    public void OnCollisionEnter(Collision collision)
    {
        Debug.Log(col);
        col = true;
    }

    public void OnCollisionExit(Collision collision)
    {
        col = false;
    }
}
