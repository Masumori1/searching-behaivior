using System.Collections.Generic;
using UnityEngine;
using VGent;

public class FingerController : MonoBehaviour
{
    private VRoidFingers fingerScript;
    [SerializeField] float ratio = 0.3f;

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
    public void Action (List<(FINGERS, float)> fingers_origin)
    {
        if (fingers_origin.Count == 0)
        {
            return;
        }
        Debug.Log(fingers_origin[0].Item1 + ", " + fingers_origin[0].Item2);
        /*
        Right/LeftFingersの指定があればそれだけ伝える
        この指定が0だと変わらないので、小さい値を入れる

        全体の指定がなく個別の指定があればそれぞれ入れていく
        */
        fingers_origin.Sort();
        List<(FINGERS, float)> fingers = new List<(FINGERS, float)>(fingers_origin);

        if (fingers[0].Item1 == FINGERS.LALL)
        {
            fingerScript.LeftFingers = fingers[0].Item2;
            if (fingers[0].Item2 == 0)
            {
                fingerScript.LeftFingers = 0.01f;
            }
            while (fingers.Count > 0 && fingers[0].Item1 < FINGERS.RALL)
            {
                fingers.RemoveAt(0);
            }
        }
        else if (fingers[0].Item1 < FINGERS.RALL)
        {
            fingerScript.LeftFingers = 0f;
            while (fingers.Count > 0 && fingers[0].Item1 < FINGERS.RALL)
            {
                switch (fingers[0].Item1)
                {
                    case FINGERS.LTHUMB:
                        fingerScript.LThumbV = fingers[0].Item2;
                        break;
                    case FINGERS.LINDEX:
                        fingerScript.LIndexV = fingers[0].Item2;
                        break;
                    case FINGERS.LMIDDLE:
                        fingerScript.LMiddleV = fingers[0].Item2;
                        break;
                    case FINGERS.LRING:
                        fingerScript.LRingV = fingers[0].Item2;
                        break;
                    case FINGERS.LLITTLE:
                        fingerScript.LLittleV = fingers[0].Item2;
                        break;

                    default:
                        Debug.Log("指の指定が変");
                        break;
                }
                fingers.RemoveAt(0);
            }
        }

        if (fingers.Count > 0 && fingers[0].Item1 == FINGERS.RALL)
        {
            fingerScript.RightFingers = fingers[0].Item2;
            if (fingers[0].Item2 == 0)
            {
                fingerScript.RightFingers = 0.01f;
            }
            fingers.RemoveAt(0);
        }
        else if (fingers.Count > 0)
        {
            fingerScript.RightFingers = 0f;
            while (fingers.Count > 0)
            {
                switch (fingers[0].Item1)
                {
                    case FINGERS.RTHUMB:
                        fingerScript.RThumbV = fingers[0].Item2;
                        break;
                    case FINGERS.RINDEX:
                        fingerScript.RIndexV = fingers[0].Item2;
                        break;
                    case FINGERS.RMIDDLE:
                        fingerScript.RMiddleV = fingers[0].Item2;
                        break;
                    case FINGERS.RRING:
                        fingerScript.RRingV = fingers[0].Item2;
                        break;
                    case FINGERS.RLITTLE:
                        fingerScript.RLittleV = fingers[0].Item2;
                        break;

                    default:
                        Debug.Log("指の指定が変");
                        break;
                }
                fingers.RemoveAt(0);
            }
        }
    }
}
