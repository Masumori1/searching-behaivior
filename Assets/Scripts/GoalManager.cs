using UnityEngine;
using VGent;

public class GoalManager : MonoBehaviour
{
    public struct ActionStruct
    {
        public string name;
        public GameObject target;

        public float destination;

        public string controller;
        public int afterFail;

        // 目標物がない場合のコンストラクタ
        public ActionStruct(string a, string b, int c)
        {
            name = a;
            target = default;
            destination = default;
            controller = b;
            afterFail = c;
        }

        // 目標物がある場合のコンストラクタ
        public ActionStruct(string a, GameObject b, string c, int d)
        {
            name = a;
            target = b;
            destination = default;
            controller = c;
            afterFail = d;
        }

        // 目標物はあるがアクション名はコントローラーが決める場合
        public ActionStruct(GameObject a, string b, int c)
        {
            name = default;
            target = a;
            destination = default;
            controller = b;
            afterFail = c;
        }

        // 目標が座標の場合
        public ActionStruct(string a, GameObject b, float c, string d, int e)
        {
            name = a;
            target = b;
            destination = c;
            controller = d;
            afterFail = e;
        }
    }

    protected ActionStruct[] actionStruct;

    public GameObject attentionTarget;
    public GameObject table;
    public GameObject target;
    public GameObject floatTarget;
    public GameObject body;

    [SerializeField] private GameObject controllerObject;   // RightHandCollider

    private LookController lookController;

    private int actionNum;
    public float minConfidence;
    private int judge;

    void Start()
    {
        lookController = GameObject.Find("BodyPhysicsModel").GetComponent<LookController>();

        actionStruct = new ActionStruct[6];
        actionStruct[0] = new ActionStruct("StandBy",body, "BodyController", 0);
        actionStruct[1] = new ActionStruct("UpHand", body, 0.6f, "ReachController", 1);
        actionStruct[2] = new ActionStruct("AdjustCard", target, "BodyController", 2);
        actionStruct[3] = new ActionStruct(target, "GrabController", 2);
        actionStruct[4] = new ActionStruct("DragCard", floatTarget, "BodyController", 4);
        actionStruct[5] = new ActionStruct("FloatCard", floatTarget, "BodyController", 3);

        actionNum = 0;
        judge = 1;
    }

    void Update()
    {
        if (actionNum >= actionStruct.Length)
        {
            return;
        }

        // 記憶に自信が有ればattentionTargetを、そうでなければactionごとに注意するオブジェクトを見る
        if (actionStruct[actionNum].target.GetComponent<Memory>() != null)
        {
            if (actionStruct[actionNum].target.GetComponent<Memory>().confidence < minConfidence)
            {
                if (controllerObject.GetComponent<RecoveryController>() == null)
                {
                    controllerObject.AddComponent<RecoveryController>();
                }
                controllerObject.GetComponent<RecoveryController>().DoAction(actionStruct[actionNum]);
                lookController.target = actionStruct[actionNum].target.transform.GetChild(0).GetComponent<MentalObject>();
                return;
            }
            else if (controllerObject.GetComponent<RecoveryController>() != null)
            {
                Destroy(controllerObject.GetComponent<RecoveryController>());
            }
        }
        else
        {
            lookController.target = attentionTarget.GetComponent<MentalObject>();
        }

        // デバッグ用
        if (actionStruct[actionNum].name != null)
        {
            Debug.Log(actionNum + actionStruct[actionNum].name);
        }
        else
        {
            Debug.Log(actionNum);
        }


        if (controllerObject.GetComponent<BaseController>() == null)
        {
            switch (actionStruct[actionNum].controller)
            {
                case "BodyController":
                    judge = controllerObject.AddComponent<BodyController>().DoAction(actionStruct[actionNum]);
                    break;
                case "ReachController":
                    judge = controllerObject.AddComponent<ReachController>().DoAction(actionStruct[actionNum]);
                    break;
                case "GrabController":
                    judge = controllerObject.AddComponent<GrabController>().DoAction(actionStruct[actionNum]);
                    break;
            }
        }
        else
        {
            judge = controllerObject.GetComponent<BaseController>().DoAction(actionStruct[actionNum]);
        }
        NextMove(judge);
    }

    private void NextMove(int judge)
    {
        // 動作が終了したらコントローラを壊す
        if (judge != 0)
        {
            Destroy(controllerObject.GetComponent<BaseController>());
        }

        if (judge == 1)         // 成功
        {
            // actionごとに注意するオブジェクトがあればその自信を上げる
            if (actionStruct[actionNum].target.GetComponent<Memory>() != null)
            {
                actionStruct[actionNum].target.GetComponent<Memory>().AddConfidence();
            }
            actionNum++;
        }
        else if (judge == -1)   // 失敗
        {
            // actionごとに注意するオブジェクトがあればその自信を下げる
            if (actionStruct[actionNum].target.GetComponent<Memory>() != null)
            {
                actionStruct[actionNum].target.GetComponent<Memory>().MinusConfidence();
            }

            actionNum = actionStruct[actionNum].afterFail;
        }
    }
}
