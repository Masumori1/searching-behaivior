using System.Collections.Generic;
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

        public List<GameObject> allowCollide;

        // 目標物がない場合のコンストラクタ
        public ActionStruct(string a, string b, int c)
        {
            name = a;
            target = default;
            destination = default;
            controller = b;
            afterFail = c;
            allowCollide = new List<GameObject>();
        }

        // 目標物がある場合のコンストラクタ
        public ActionStruct(string a, GameObject b, string c, int d)
        {
            name = a;
            target = b;
            destination = default;
            controller = c;
            afterFail = d;
            allowCollide = new List<GameObject>();
        }

        // 目標物はあるがアクション名はコントローラーが決める場合
        public ActionStruct(GameObject a, string b, int c)
        {
            name = default;
            target = a;
            destination = default;
            controller = b;
            afterFail = c;
            allowCollide = new List<GameObject>();
        }

        // 目標が座標の場合
        public ActionStruct(string a, GameObject b, float c, string d, int e)
        {
            name = a;
            target = b;
            destination = c;
            controller = d;
            afterFail = e;
            allowCollide = new List<GameObject>();
        }
    }

    protected ActionStruct[] actionStruct;

    public GameObject attentionTarget;
    public GameObject table;
    public GameObject tableOverThere;
    public GameObject target;
    public GameObject floatTarget;
    public GameObject body;

    [SerializeField] private GameObject controllerObject;   // RightHandCollider

    private LookController lookController;
    private TactileSensor tactileSensor;

    private int actionNum;
    public float minConfidence;
    private int judge;

    void Start()
    {
/*
        // カードを引きずって持ち上げる
        actionStruct = new ActionStruct[6];
        actionStruct[0] = new ActionStruct("StandBy", body, "BodyController", 0);
        actionStruct[1] = new ActionStruct("UpHand", body, 0.9f, "ReachController", 1);
        actionStruct[2] = new ActionStruct("AdjustCard", target, "AllowCollideController", 2);
        actionStruct[2].allowCollide.Add(table);
        actionStruct[2].allowCollide.Add(target);
        actionStruct[3] = new ActionStruct(target, "GrabController", 2);
        actionStruct[3].allowCollide.Add(table);
        actionStruct[3].allowCollide.Add(tableOverThere);
        actionStruct[3].allowCollide.Add(target);
        actionStruct[4] = new ActionStruct("DragCard", table, "AllowCollideController", 4);
        actionStruct[4].allowCollide.Add(table);
        actionStruct[4].allowCollide.Add(tableOverThere);
        actionStruct[4].allowCollide.Add(target);
        actionStruct[5] = new ActionStruct("FloatCard", floatTarget, "AllowCollideController", 2);
        actionStruct[5].allowCollide.Add(table);
        actionStruct[5].allowCollide.Add(tableOverThere);
        actionStruct[5].allowCollide.Add(target);
*/
        // カードを持ち上げる
        actionStruct = new ActionStruct[5];
        actionStruct[0] = new ActionStruct("StandBy",body, "BodyController", 0);
        actionStruct[1] = new ActionStruct("UpHand", body, 0.75f, "ReachController", 1);
        actionStruct[2] = new ActionStruct("AdjustCard", target, "AllowCollideController", 2);
        actionStruct[3] = new ActionStruct(target, "GrabController", 2);
        actionStruct[3].allowCollide.Add(table);
        actionStruct[3].allowCollide.Add(tableOverThere);
        actionStruct[3].allowCollide.Add(target);
        actionStruct[4] = new ActionStruct("FloatCard", floatTarget, "AllowCollideController", 2);
        actionStruct[4].allowCollide.Add(table);
        actionStruct[4].allowCollide.Add(tableOverThere);
        actionStruct[4].allowCollide.Add(target);
/*
        // カップを掴んで持ち上げる
        actionStruct = new ActionStruct[5];
        actionStruct[0] = new ActionStruct("StandBy",body, "BodyController", 0);
        actionStruct[1] = new ActionStruct("UpHand", body, 0.85f, "ReachController", 1);
        actionStruct[2] = new ActionStruct("AdjustTeacup", target, "AllowCollideController", 2);
        actionStruct[2].allowCollide.Add(target);
        actionStruct[2].allowCollide.Add(table);
        actionStruct[2].allowCollide.Add(tableOverThere);
        actionStruct[3] = new ActionStruct(target, "GrabController", 2);
        actionStruct[3].allowCollide.Add(target);
        actionStruct[3].allowCollide.Add(table);
        actionStruct[3].allowCollide.Add(tableOverThere);
        actionStruct[4] = new ActionStruct("FloatTeacup", floatTarget, "AllowCollideController", 2);
        actionStruct[4].allowCollide.Add(target);
        actionStruct[4].allowCollide.Add(table);
        actionStruct[4].allowCollide.Add(tableOverThere);

        // 棚に手を伸ばす
        actionStruct = new ActionStruct[2];
        actionStruct[0] = new ActionStruct("StandBy", body, "BodyController", 0);
        actionStruct[1] = new ActionStruct("AdjustShelf", target, "BodyController", 1);
        actionStruct[1].allowCollide.Add(target);
*/
        actionNum = 0;
        judge = 1;
        
        lookController = GameObject.Find("BodyPhysicsModel").GetComponent<LookController>();
        tactileSensor = this.GetComponent<TactileSensor>();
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
                controllerObject.GetComponent<RecoveryController>().DoAction(new ActionStruct());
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
                case "AllowCollideController":
                    judge = controllerObject.AddComponent<AllowCollideController>().DoAction(actionStruct[actionNum]);
                    break;
                default:
                    judge = -1;
                    break;

            }
        }
        else
        {
            judge = controllerObject.GetComponent<BaseController>().DoAction(actionStruct[actionNum]);
        }
        JudgeNextMove(judge);
    }

    private void JudgeNextMove(int judge)
    {
        // デバッグ用
        if (actionStruct[actionNum].name != null)
        {
            Debug.Log(actionNum + actionStruct[actionNum].name + ", Judge : " + judge);
        }
        else
        {
            Debug.Log(actionNum + ", Judge : " + judge);
        }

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
            // 行動の基準の記憶の信頼度も下げる
            actionStruct[actionNum].target.GetComponent<Memory>()?.MinusConfidence();
            // ぶつかったらダメなのにぶつかった物の記憶の信頼度を下げる
            FindNotAllowedCollisionAndMinusConfidence();
            actionNum = actionStruct[actionNum].afterFail;
        }
    }

    void FindNotAllowedCollisionAndMinusConfidence ()
    {
        List<GameObject> collisions = tactileSensor.CheckRightHandCollide();
        foreach (GameObject collision in collisions)
        {
            if (actionStruct[actionNum].allowCollide.IndexOf(collision) < 0)
            {
                if (collision.GetComponent<Memory>() != null)
                {
                    collision.GetComponent<Memory>().MinusConfidence();
                    controllerObject.AddComponent<RecoveryController>();
                    controllerObject.GetComponent<RecoveryController>().DoAction(new ActionStruct());
                    ActionStruct recoveryAction = new ActionStruct(collision, "BodyController", actionNum);
                    lookController.target = recoveryAction.target.transform.GetChild(0).GetComponent<MentalObject>();
                }
            }
        }
    }
}