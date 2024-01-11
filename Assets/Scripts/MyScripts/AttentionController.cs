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
    [SerializeField] private GameObject currentTarget;              // 今信念が足りずに見ないといけないもの
    [SerializeField] private MentalObject currentMentalTarget;      // 上の記憶上の位置を表す
    [SerializeField] private bool ifAttention;                      // 確認動作中か

    // 目を離す条件設定、それぞれが満たされたら目を離す
    // [SerializeField] private bool keepLookingIf1Need;               // 必要な信念の強さが1なら目を離さないようにしてみたけど、そうしなくても目を離さなかったから意味ないかも
    [SerializeField] private bool needAdditionalBelief = false;     // 必要な信念+α(上限あり)
    [SerializeField] private float additionalBelief = 0.15f;        // 上のα
    [SerializeField] private bool needAdditionalTime = false;       // 必要な信念になってから数瞬
    [SerializeField] private float additionalTimeScale = 0.2f;      // 必要な信念にかけることで上の具体的な追加時間になる係数
    private float additionalElapsedTime = 0f;                       // 信念が足りている状態での経過時間
    [SerializeField] private bool needIntegral = false;             // 必要な信念の積分値（必要な信念の強さに応じた値）
    [SerializeField] private float integralScale = 5f;              // 必要な信念の強さにかけることで上の必要な積分値になる係数
    private float nowIntegralValue;                                 // 信念の積分値を求めていく

    // Debug用
    [SerializeField] private int attentionCount = 0;            // 確認した回数
    [SerializeField] private float attentionTimeSum = 0f;       // 確認した時間の和
    private float attentionStartTime = 0f;                      // 今の確認を始めた時間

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
            currentTarget = keepLookingTarget.gameObject;
            currentMentalTarget.transform.position = character.Memory.GetPos(currentTarget);
            lookController.target = currentMentalTarget;
            return;
        }

        UpdateConditions();
        GameObject currentTargetCopy = currentTarget;

        // 今見ている物が無い、もしくは確認している物が目を離して良ければ他に必要なものを見る
        if ((currentTarget == null) || ((currentTarget != null) && IfSufficient(currentTarget)))
        {
            ResetConditions();
            if (ifAttention)
            {
                attentionTimeSum += Time.time - attentionStartTime;
                ifAttention = false;
            }

            currentTarget = FindInsufficientObject();
            if (currentTarget != null)
            {
                // 信念が必要なものを見始めた
                currentMentalTarget.transform.position = character.Memory.GetPos(currentTarget);
                ifAttention = true;
                Debug.Log("Look " + currentTarget.name);
                attentionStartTime = Time.time;
                attentionCount++;
            }
        }
        else
        {
            currentMentalTarget.transform.position = character.Memory.GetPos(currentTarget);
        }

        // 他に見ないといけないものが無い場合はdefaultか今と同じものを見る
        if (currentTarget == null)
        {
            if (defaultTarget != null)
            {
                currentTarget = defaultTarget.gameObject;
            }
            else if (lookController.target != null)
            {
                currentTarget = currentTargetCopy;
            }
            else
            {
                return;
            }
        }
        currentMentalTarget.transform.position = character.Memory.GetPos(currentTarget);
        lookController.target = currentMentalTarget;
    }

    // currentTargetの目を離す条件の時間や積分値の更新（毎フレーム1回ずつ呼ばれる）
    private void UpdateConditions()
    {
        // currentTargetがnullなら何もしない
        if (currentTarget == null)
        {
            return;
        }

        // リストの状況を取得
        (bool, float) listResult = IfSufficientListAndFindMaxBelief(currentTarget);

        if (needAdditionalTime)
        {
            if (listResult.Item1)
            {
                additionalElapsedTime += Time.deltaTime;
            }
        }

        if (needIntegral)
        {
            nowIntegralValue += character.Memory.GetBelief(currentTarget) * Time.deltaTime;
        }
    }

    // 設定された全ての条件を満たしているかを返す
    // すでにリストに無くても、目を離す条件を満たしていなければ満たしていないとする
    private bool IfSufficient (GameObject target)
    {
        // 1つでも満たしていなければfalseが返される
        // その場で返すと他の条件の処理が出来ない恐れがあるので、最後に返す
        bool result = true;

        // 何の条件も無い場合の結果
        (bool, float) listResult = IfSufficientListAndFindMaxBelief(target);

        // 信念の強さが1必要ならずっと見続ける
        /* if (keepLookingIf1Need && (listResult.Item2 == 1f))
        {
            return true;
        }*/


        if (!listResult.Item1)
        {
            result = false;
        }

        if (needAdditionalBelief)
        {
            // 必要な信念の強さ+αに今の信念が届いていなければfalseを返す
            if (Mathf.Clamp01(listResult.Item2 + additionalBelief) > character.Memory.GetBelief(target))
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
    private GameObject FindInsufficientObject()
    {
        // 親ノードの必要な信念が足りているかから見ていく
        foreach (AttentionStruct component in parentAttentionList)
        {
            if (component.belief >= character.Memory.GetBelief(component.obj))
            {
                return component.obj;
            }
        }

        // 子ノードの必要な信念が足りているかを見ていく
        foreach (AttentionStruct component in currentAttentionList)
        {
            if (component.belief >= character.Memory.GetBelief(component.obj))
            {
                return component.obj;
            }
        }

        // 何もなければnullを返す
        return null;
    }

    // リスト内でtargetの必要な信念の強さが一番高い物を探し、足りているか返す
    // 一番高かった信念の強さも返す
    private (bool, float) IfSufficientListAndFindMaxBelief(GameObject target)
    {
        float maxBelief = 0f;
        foreach (AttentionStruct component in parentAttentionList)
        {
            if (component.obj == target)
            {
                if (component.belief > maxBelief)
                {
                    maxBelief = component.belief;
                }
            }
        }
        foreach (AttentionStruct component in currentAttentionList)
        {
            if (component.obj == target)
            {
                if (component.belief > maxBelief)
                {
                    maxBelief = component.belief;
                }
            }
        }

        if (maxBelief > character.Memory.GetBelief(target))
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

    public void LogAttentionResult ()
    {
        if (ifAttention)
        {
            Debug.Log("Attention count : " + attentionCount + ", Attention time : " + (attentionTimeSum + Time.time - attentionStartTime));
            return;
        }
        Debug.Log("Attention count : " + attentionCount + ", Attention time : " + attentionTimeSum);
    }
}