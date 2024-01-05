using System.Collections.Generic;
using UnityEngine;
using VGent;

public class FingerController : MonoBehaviour
{
    private VRoidFingers fingerScript;

    // 最初を全ての指とすることで、探索の手間を省く
    public enum FINGERS
    {
        LALL,
        LTHUMB,
        LINDEX,
        LMIDDLE,
        LRING,
        LLITTLE,
        RALL,
        RTHUMB,
        RINDEX,
        RMIDDLE,
        RRING,
        RLITTLE
    }

    private void Start()
    {
        fingerScript = GetComponent<Character>().Body.gameObject.GetComponent<VRoidFingers>();
    }


    // 指を指示通りに曲げる
    // 指示された指の重複は許容しない
    public void Action (List<(FINGERS, float)> fingers_origin, float actionTime)
    {
        if (fingers_origin.Count == 0)
        {
            return;
        }

        // Right/LeftFingersの指定に関わらず値を入れていく
        // SetFingersでVRoidFingersに適切な指示が行く
        fingers_origin.Sort();
        List<(FINGERS, float)> fingers = new List<(FINGERS, float)>(fingers_origin);

        float[] fingerVals = new float[12];
        for (int i = 0; i < fingerVals.Length; i++)
        {
            fingerVals[i] = -1f;
        }

        // 重複している指があれば後ろの値を優先する
        // 特にデバッグは表示しない
        foreach ((FINGERS, float) finger in fingers)
        {
            fingerVals[(int)finger.Item1] = finger.Item2;
        }
        SetFingers(fingerVals);

        // 指示された値と今の値が一番違う指でも動作終了までに曲がりきるよう、ratioを調整する
        // 指の曲げ伸ばしが速すぎると違和感があるので、Clampで抑える
        fingerScript.ratio = Mathf.Clamp(FindmaxDiff() / actionTime, 0f, 0.2f);
        // Debug.Log("ratio: " + fingerScript.ratio);
    }

    // それぞれの要素がFINGERSの各指と一致するような配列valsを引数とする
    // 指示が無い場合は-1、ALLに指示があれば他の指は無視するが、実装の楽さのためleft/rightFingersは使わない
    private void SetFingers (float[] vals)
    {
        if (vals[(int) FINGERS.LALL] >= 0)
        {
            fingerScript.LThumbV = vals[(int)FINGERS.LALL];
            fingerScript.LIndexV = vals[(int)FINGERS.LALL];
            fingerScript.LMiddleV = vals[(int)FINGERS.LALL];
            fingerScript.LRingV = vals[(int)FINGERS.LALL];
            fingerScript.LLittleV = vals[(int)FINGERS.LALL];
        }
        else
        {
            fingerScript.LeftFingers = 0f;
            if (vals[(int)FINGERS.LTHUMB] >= 0f)
            {
                fingerScript.LThumbV = vals[(int)FINGERS.LTHUMB];
            }
            if (vals[(int)FINGERS.LINDEX] >= 0f)
            {
                fingerScript.LIndexV = vals[(int)FINGERS.LINDEX];
            }
            if (vals[(int)FINGERS.LMIDDLE] >= 0f)
            {
                fingerScript.LMiddleV = vals[(int)FINGERS.LMIDDLE];
            }
            if (vals[(int)FINGERS.LRING] >= 0f)
            {
                fingerScript.LRingV = vals[(int)FINGERS.LRING];
            }
            if (vals[(int)FINGERS.LLITTLE] >= 0f)
            {
                fingerScript.LLittleV = vals[(int)FINGERS.LLITTLE];
            }
        }
        if (vals[(int)FINGERS.RALL] >= 0)
        {
            fingerScript.RThumbV = vals[(int)FINGERS.RALL];
            fingerScript.RIndexV = vals[(int)FINGERS.RALL];
            fingerScript.RMiddleV = vals[(int)FINGERS.RALL];
            fingerScript.RRingV = vals[(int)FINGERS.RALL];
            fingerScript.RLittleV = vals[(int)FINGERS.RALL];
        }
        else
        {
            fingerScript.RightFingers = 0f;
            if (vals[(int)FINGERS.RTHUMB] >= 0f)
            {
                fingerScript.RThumbV = vals[(int)FINGERS.RTHUMB];
            }
            if (vals[(int)FINGERS.RINDEX] >= 0f)
            {
                fingerScript.RIndexV = vals[(int)FINGERS.RINDEX];
            }
            if (vals[(int)FINGERS.RMIDDLE] >= 0f)
            {
                fingerScript.RMiddleV = vals[(int)FINGERS.RMIDDLE];
            }
            if (vals[(int)FINGERS.RRING] >= 0f)
            {
                fingerScript.RRingV = vals[(int)FINGERS.RRING];
            }
            if (vals[(int)FINGERS.RLITTLE] >= 0f)
            {
                fingerScript.RLittleV = vals[(int)FINGERS.RLITTLE];
            }
        }
    }

    // 今の指の値と指示値の差の最大値を求めて返す
    private float FindmaxDiff ()
    {
        float result = 0f;
        float temp = fingerScript.FindCurrentDiff(FINGERS.LTHUMB, fingerScript.LThumbV);
        if (result < temp)
        {
            result = temp;
        }
        temp = fingerScript.FindCurrentDiff(FINGERS.LINDEX, fingerScript.LIndexV);
        if (result < temp)
        {
            result = temp;
        }
        temp = fingerScript.FindCurrentDiff(FINGERS.LMIDDLE, fingerScript.LMiddleV);
        if (result < temp)
        {
            result = temp;
        }
        temp = fingerScript.FindCurrentDiff(FINGERS.LRING, fingerScript.LRingV);
        if (result < temp)
        {
            result = temp;
        }
        temp = fingerScript.FindCurrentDiff(FINGERS.LLITTLE, fingerScript.LLittleV);
        if (result < temp)
        {
            result = temp;
        }
        temp = fingerScript.FindCurrentDiff(FINGERS.RTHUMB, fingerScript.RThumbV);
        if (result < temp)
        {
            result = temp;
        }
        temp = fingerScript.FindCurrentDiff(FINGERS.RINDEX, fingerScript.RIndexV);
        if (result < temp)
        {
            result = temp;
        }
        temp = fingerScript.FindCurrentDiff(FINGERS.RMIDDLE, fingerScript.RMiddleV);
        if (result < temp)
        {
            result = temp;
        }
        temp = fingerScript.FindCurrentDiff(FINGERS.RRING, fingerScript.RRingV);
        if (result < temp)
        {
            result = temp;
        }
        temp = fingerScript.FindCurrentDiff(FINGERS.RLITTLE, fingerScript.RLittleV);
        if (result < temp)
        {
            result = temp;
        }
        return result;
    }
}
