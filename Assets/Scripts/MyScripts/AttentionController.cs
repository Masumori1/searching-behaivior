using UnityEngine;
using VGent;
using System.Collections.Generic;

[DefaultExecutionOrder(2)]
public class AttentionController : MonoBehaviour
{
    private Character character;
    private LookController lookController;

    static int nextId = 0;

    int nowId;

    private MentalObject keepLookingTarget;     // 下のリストとは違い、値が入っていれば必ずそれを見る
    private List<AttentionStruct> currentAttentionList;
    private List<AttentionStruct> parentAttentionList;
    public struct AttentionStruct
    {
        public GameObject obj;          // 見る対象
        public MentalObject mentalObj;  // 対象のMentalObject
        public float belief;            // 必要な信念の強さ

        public AttentionStruct(GameObject _obj, float _belief)
        {
            obj = _obj;
            mentalObj = obj.GetComponent<MentalObject>();
            belief = _belief;
        }
    }

    [SerializeField] private MentalObject defaultTarget;    // 特に見るものが無い場合の注視対象
    private MentalObject currentTarget;                     // 今信念が足りずに見ないといけないもの

    // 目を離す条件設定、それぞれが満たされたら目を離す
    [SerializeField] private bool needAdditionalBelief = false;     // 必要な信念+α(上限あり)
    [SerializeField] private float additionalBelief = 0.15f;        // 上のα
    [SerializeField] private bool needAdditionalTime = false;       // 必要な信念になってから数瞬
    [SerializeField] private float additionalTimeScale = 0.2f;      // 必要な信念にかけることで上の具体的な追加時間になる係数
    private float additionalElapsedTime = 0f;                       // 信念が足りている状態での経過時間
    [SerializeField] private bool needIntegral = false;             // 必要な信念の積分値（必要な信念の強さに応じた値）
    [SerializeField] private float integralScale = 5f;              // 必要な信念の強さにかけることで上の必要な積分値になる係数
    private float nowIntegralValue;                                 // 信念の積分値を求めていく

    private void Start()
    {
        character = GetComponent<Character>();
        lookController = character.Body.gameObject.GetComponent<LookController>();
        currentAttentionList = new List<AttentionStruct>();
        parentAttentionList = new List<AttentionStruct>();
    }

    private void FixedUpdate()
    {
        if (keepLookingTarget != null)
        {
            lookController.target = keepLookingTarget;
            return;
        }
        if (currentTarget == null)
        {
            // リスト内で信念が足りていないものがあればそれを見る
            currentTarget = FindInsufficientObject();
        }
        else
        {
            // 今のtargetから目を離して良い条件が揃っているか調べる
            if (IfSufficient(currentTarget))
            {
                // 目を離す条件に必要な変数の初期化
                ResetCondition();
                currentTarget = FindInsufficientObject();   // 足りているなら他に足りないものを見る
            }
        }
        lookController.target = currentTarget;

        // 何も見るものが無い場合にはデフォルトへ視線を戻す
        if ((currentTarget == null) && (defaultTarget != null))
        {
            lookController.target = defaultTarget;
        }
    }

    public void AddListForLeaf(GameObject obj, float belief)
    {
        currentAttentionList.Add(new AttentionStruct(obj, belief));
    }
    public void AddListForParent(GameObject obj, float belief)
    {
        parentAttentionList.Add(new AttentionStruct(obj, belief));
    }

    public void SetKeepLookingTarget (GameObject obj)
    {
        keepLookingTarget = obj.GetComponent<MentalObject>();
    }

    public void RemoveKeepLookingTarget (GameObject obj)
    {
        if (obj == keepLookingTarget.gameObject)
        {
            keepLookingTarget = null;
        }
    }

    public void RemoveList(GameObject obj, float belief)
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

    public void RemoveParentList(GameObject obj, float belief)
    {
        foreach (AttentionStruct component in parentAttentionList)
        {
            if ((component.obj == obj) && (component.belief == belief))
            {
                parentAttentionList.Remove(component);
            }
            return;
        }
    }

    // リストの中から信念が足りないものを返す
    private MentalObject FindInsufficientObject()
    {
        // 親ノードの必要な信念が足りているかから見ていく
        foreach (AttentionStruct component in parentAttentionList)
        {
            if (component.belief >= character.Memory.GetBelief(component.obj))
            {
                return component.mentalObj;
            }
        }

        // 子ノードの必要な信念が足りているかを見ていく
        foreach (AttentionStruct component in currentAttentionList)
        {
            if (component.belief >= character.Memory.GetBelief(component.obj))
            {
                return component.mentalObj;
            }
        }

        // 何もなければnullを返す
        return null;
    }

    // 設定された全ての条件を満たしているかを返す
    private bool IfSufficient(MentalObject target)
    {
        // 1つでも満たしていなければfalseが返される
        // その場で返すと他の条件の処理が出来ない恐れがあるので、最後に返す
        bool result = true;

        // 何の条件も無い場合の結果
        (bool, float) listResult = IfSufficientListAndFindMaxBelief(target);
        if (!listResult.Item1)
        {
            result = false;
        }

        if (needAdditionalBelief)
        {
            // 必要な信念の強さ+αに今の信念が届いていなければfalseを返す
            if (Mathf.Clamp01(listResult.Item2 + additionalBelief) > character.Memory.GetBelief(target.gameObject))
            {
                result = false;
            }
        }

        if (needAdditionalTime)
        {
            if (listResult.Item1)
            {
                additionalElapsedTime += Time.deltaTime;
            }
            if ((additionalTimeScale * listResult.Item2) > additionalElapsedTime)
            {
                result = false;
            }
        }

        if (needIntegral)
        {
            nowIntegralValue += character.Memory.GetBelief(target.gameObject) * Time.deltaTime;
            if (nowIntegralValue < (integralScale * listResult.Item2))
            {
                result = false;
            }
        }

        return result;
    }

    // リスト内でtargetの必要な信念の強さが一番高い物を探し、足りているか返す
    // 一番高かった信念の強さも返す
    private (bool, float) IfSufficientListAndFindMaxBelief(MentalObject target)
    {
        float maxBelief = 0f;
        foreach (AttentionStruct component in parentAttentionList)
        {
            if (component.mentalObj == target)
            {
                if (component.belief > maxBelief)
                {
                    maxBelief = component.belief;
                }
            }
        }
        foreach (AttentionStruct component in currentAttentionList)
        {
            if (component.mentalObj == target)
            {
                if (component.belief > maxBelief)
                {
                    maxBelief = component.belief;
                }
            }
        }

        if (maxBelief > character.Memory.GetBelief(target.gameObject))
        {
            return (false, maxBelief);
        }
        else
        {
            return (true, maxBelief);
        }
    }

    private void ResetCondition ()
    {
        additionalElapsedTime = 0f;
        nowIntegralValue = 0f;
    }
}