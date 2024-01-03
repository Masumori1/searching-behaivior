using UnityEngine;
using VGent;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    /*
     * 掴む場合
     * 動作後掴めるか判定する
     * 掴めればバネを設置して成功
     * 掴めなければ失敗、指を広げる
     *
     * 放す場合
     * 動作後バネを破壊して成功
     */
    public class DoGrab : DoBase
    {
        [SerializeField] private bool wantToGrab;

        [SerializeField] private GrabbedObject grabbedObject;

        private GrabController grabController;
        private List<(FingerController.FINGERS, float)> grabMissFingers;

        public override void OnAwake()
        {
            base.OnAwake();
            ResetStatus();

            if (perceptionObject == null)
            {
                // 動作対象も掴む対象もわからないのでデバッグを残す
                Debug.Log("掴む/放す対象がありません");
            }
            else
            {
                if (grabbedObject == null)
                {
                    grabbedObject = perceptionObject.GetComponent<GrabbedObject>();
                    if (grabbedObject == null)
                    {
                        Debug.Log("PerceptionObjectにGrabbedObjectクラスが入っていません");
                    }
                }
            }

            grabController = this.gameObject.GetComponent<Character>().GrabController;

            grabMissFingers = new List<(FingerController.FINGERS, float)>();
            grabMissFingers.Add((FingerController.FINGERS.RALL, 0.4f));
        }

        public override TaskStatus OnUpdate()
        {
            // すでに掴めて/放せていれば成功
            if (wantToGrab == character.GrabController.IfGrab(grabbedObject.gameObject))
            {
                return TaskStatus.Success;
            }

            base.OnUpdate();

            if (nowStatus == STATUS.AFTER_MOVE)
            {
                if (wantToGrab)
                {
                    // 掴めれば成功、そうでなければ失敗
                    if (grabbedObject.Grabed())
                    {
                        grabController.Add(grabbedObject);
                        OnSuccess();
                        return TaskStatus.Success;
                    }
                    SendActionFailureToParent();
                    character.FingerController.Action(grabMissFingers, 0.3f);
                    OnFailure();
                    return TaskStatus.Failure;
                }
                else
                {
                    // 放して成功を返す
                    grabbedObject.Released();
                    grabController.Remove(grabbedObject);
                    OnSuccess();
                    return TaskStatus.Success;
                }
            }
            return TaskStatus.Running;
        }
    }
}