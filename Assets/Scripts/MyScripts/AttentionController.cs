using UnityEngine;
using VGent;
using System.Collections.Generic;

[DefaultExecutionOrder(2)]
public class AttentionController : MonoBehaviour
{
    private Character character;
    private LookController lookController;

    private MentalObject keepLookingTarget;     // 下のリストとは違い、値が入っていれば必ずそれを見る
    private List<AttentionStruct> currentAttentionList;
    private List<AttentionStruct> parentAttentionList;
    [System.Serializable]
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

    [SerializeField] private MentalObject defaultTarget;            // 特に見るものが無い場合の注視対象
    [SerializeField] private AttentionStruct currentTarget;         // 今信念が足りずに見ないといけないもの

    // 目を離す条件設定、それぞれが満たされたら目を離す
    [SerializeField] private bool keepLookingIf1Need;               // 必要な信念の強さが1なら目を離さない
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
        // 見なければいけないものがあればそれを見る
        if (keepLookingTarget != null)
        {
            lookController.target = keepLookingTarget;
            return;
        }

        UpdateConditions();

        // 今見ている物が無い、もしくは目を離して良ければ他に必要なものを見る
        if ((currentTarget.obj == null) || ((currentTarget.obj != null) && IfSufficient(currentTarget.mentalObj)))
        {
            ResetConditions();
            currentTarget = FindInsufficientObject();
        }

        // 他に見ないといけないものが無い場合はdefaultか今と同じものを見る
        if (currentTarget.mentalObj == null)
        {
            if (defaultTarget == null)
            {
                currentTarget.mentalObj = lookController.target;
            }
            else
            {
                currentTarget.mentalObj = defaultTarget;
            }
        }
        lookController.target = currentTarget.mentalObj;
    }

    // currentTargetの目を離す条件の時間や積分値の更新（毎フレーム1回ずつ呼ばれる）
    private void UpdateConditions()
    {
        // currentTargetがnullなら何もしない
        if (currentTarget.obj == null)
        {
            return;
        }

        // リストの状況を取得
        (bool, float) listResult = IfSufficientListAndFindMaxBelief(currentTarget.mentalObj);

        if (needAdditionalTime)
        {
            if (listResult.Item1)
            {
                additionalElapsedTime += Time.deltaTime;
            }
        }

        if (needIntegral)
        {
            nowIntegralValue += character.Memory.GetBelief(currentTarget.obj) * Time.deltaTime;
        }
    }

    // 設定された全ての条件を満たしているかを返す
    // すでにリストに無くても、目を離す条件を満たしていなければ満たしていないとする
    private bool IfSufficient (MentalObject target)
    {
        // 1つでも満たしていなければfalseが返される
        // その場で返すと他の条件の処理が出来ない恐れがあるので、最後に返す
        bool result = true;

        // 何の条件も無い場合の結果
        (bool, float) listResult = IfSufficientListAndFindMaxBelief(target);

        // 信念の強さが1必要ならずっと見続ける
        if (keepLookingIf1Need && (listResult.Item2 == 1f))
        {
            return true;
        }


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
            if ((additionalTimeScale * listResult.Item2) > additionalElapsedTime)
            {
                result = false;
            }
        }

        if (needIntegral)
        {
            if (nowIntegralValue < (integralScale * listResult.Item2))
            {
                result = false;
            }
        }

        return result;
    }

    // リストの中から信念が足りないものを返す
    private AttentionStruct FindInsufficientObject()
    {
        // 親ノードの必要な信念が足りているかから見ていく
        foreach (AttentionStruct component in parentAttentionList)
        {
            if (component.belief >= character.Memory.GetBelief(component.obj))
            {
                return component;
            }
        }

        // 子ノードの必要な信念が足りているかを見ていく
        foreach (AttentionStruct component in currentAttentionList)
        {
            if (component.belief >= character.Memory.GetBelief(component.obj))
            {
                return component;
            }
        }

        // 何もなければdefaultを返す
        return default;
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

    private void ResetConditions ()
    {
        additionalElapsedTime = 0f;
        nowIntegralValue = 0f;
    }

    // 以下それぞれのリストなどに追加・削除する関数（外から呼ばれる）
    public void AddListForLeaf(GameObject obj, float belief)
    {
        currentAttentionList.Add(new AttentionStruct(obj, belief));
    }

    public void AddParentList(GameObject obj, float belief)
    {
        parentAttentionList.Add(new AttentionStruct(obj, belief));
    }

    public void SetKeepLookingTarget(GameObject obj)
    {
        keepLookingTarget = obj.GetComponent<MentalObject>();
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

    public void RemoveKeepLookingTarget(GameObject obj)
    {
        if (obj == keepLookingTarget.gameObject)
        {
            keepLookingTarget = null;
        }
    }
}