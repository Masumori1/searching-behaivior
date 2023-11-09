using UnityEngine;
using VGent;
using System.Collections.Generic;

[DefaultExecutionOrder(2)]
public class AttentionController : MonoBehaviour
{
    private Character character;
    private LookController lookController;

    private List<AttentionStruct> currentAttentionList;
    private List<AttentionStruct> parentAttentionList;
    public struct AttentionStruct
    {
        public GameObject obj;  // 見る対象
        public MentalObject mentalObj;  // 対象のMentalObject
        public float belief;    // 必要な信念の強さ

        public AttentionStruct (GameObject _obj, float _belief)
        {
            obj = _obj;
            mentalObj = obj.GetComponent<MentalObject>();
            belief = _belief;
        }
    }

    [SerializeField] private MentalObject defaultObj;

    private void Start()
    {
        character = GetComponent<Character>();
        lookController = character.Body.gameObject.GetComponent<LookController>();
        currentAttentionList = new List<AttentionStruct>();
        parentAttentionList = new List<AttentionStruct>();
    }

    private void FixedUpdate()
    {
        bool seted = false;
        // 今の葉ノードの前提条件を満たすように視線を動かす
        foreach (AttentionStruct component in currentAttentionList)
        {
            // 必要な信念の強さに達していなければそれを見る
            if (component.belief > character.Memory.GetBelief(component.obj))
            {
                lookController.target = component.mentalObj;
                seted = true;
                break;
            }
        }
        // 今の葉ノードの親の前提条件を満たすように視線を動かす
        if (!seted)
        {
            foreach (AttentionStruct component in parentAttentionList)
            {
                // 必要な信念の強さに達していなければそれを見る
                if (component.belief > character.Memory.GetBelief(component.obj))
                {
                    lookController.target = component.mentalObj;
                    seted = true;
                    break;
                }
            }
        }

        // 何も見るものが無い場合にはデフォルトへ視線を戻す
        if (!seted && (defaultObj != null))
        {
            lookController.target = defaultObj;
        }
    }

    public void AddListForLeaf (GameObject obj, float belief)
    {
        currentAttentionList.Add(new AttentionStruct(obj, belief));
    }
    public void AddListForParent(GameObject obj, float belief)
    {
        parentAttentionList.Add(new AttentionStruct(obj, belief));
    }

    public void RemoveList (GameObject obj, float belief)
    {
        foreach (AttentionStruct component in currentAttentionList)
        {
            if ((component.obj == obj) && (component.belief == belief))
            {
                currentAttentionList.Remove(component);
            }
            return;
        }
    }
}