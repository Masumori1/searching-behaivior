using UnityEngine;
using System.Collections.Generic;

public class GrabController : MonoBehaviour
{
    [SerializeField]
    private List<TargetObject> grabObjects;

    // 目標達成したか失敗を返す関数
    public void MoveTowardGoal (bool grab, TargetObject target)
    {
        if (grab == ReplyIfGrab(target))    // すでに目標を達成している場合
        {
            // 次に進む
        }
        else            // 目標未達成の場合
        {
            // それぞれの動作を指示する
            
        }
    }

    // 掴んでいるかを返す関数
    private bool ReplyIfGrab (TargetObject target)
    {
        return grabObjects.Contains(target);
    }

    public void Add(TargetObject target)
    {
        grabObjects.Add(target);
    }

    public void Remove(TargetObject target)
    {
        grabObjects.Remove(target);
    }
}
