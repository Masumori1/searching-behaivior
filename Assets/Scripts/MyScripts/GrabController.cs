using UnityEngine;
using System.Collections.Generic;
using VGent;

public class GrabController : MonoBehaviour
{
    // 今掴んでいるオブジェクト
    [SerializeField]
    private List<GrabbedObject> grabObjects;

    private Character character;

    private void Start()
    {
        character = GetComponent<Character>();
    }

    // 掴んでいるかを返す関数
    private bool IfGrab (GrabbedObject target)
    {
        return grabObjects.Contains(target);
    }

    public bool IfGrab(GameObject target)
    {
        foreach (GrabbedObject obj in grabObjects)
        {
            if (obj.gameObject == target)
            {
                return true;
            }
        }
        return false;
    }

    public void Add(GrabbedObject target)
    {
        grabObjects.Add(target);
        character.Memory.UpdateMemoryState(target.gameObject, Memory.STATE.GRABBED);
    }

    public void Remove(GrabbedObject target)
    {
        grabObjects.Remove(target);
        character.Memory.UpdateMemoryState(target.gameObject, Memory.STATE.RELEASED);
    }
}
