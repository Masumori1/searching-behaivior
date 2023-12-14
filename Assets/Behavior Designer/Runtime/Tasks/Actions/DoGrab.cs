using UnityEngine;
using VGent;

namespace BehaviorDesigner.Runtime.Tasks
{
    /*
     * 掴む場合
     * 動作後掴めるか判定する
     * 掴めればバネを設置して成功
     * 掴めなければ失敗
     *
     * 放す場合
     * 動作後バネを破壊して成功
     */
    public class DoGrab : DoAction
    {
        [SerializeField]
        private bool wantToGrab;

        [SerializeField] private GrabbedObject grabbedObject;

        private GrabController grabController;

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
                    Debug.Log("PerceptionObjectにTargetObjectクラスが入っていません");
                }
            }

            grabController = this.gameObject.GetComponent<Character>().GrabController;
        }

        public override TaskStatus OnUpdate()
        {
            // すでに掴めて/放せていれば成功
            if (wantToGrab == (bool)this.Owner.GetVariable(VariablesController.isGrabbingName).GetValue())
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
                        return TaskStatus.Success;
                    }
                    SendActionFailureToParent();
                    return TaskStatus.Failure;
                }
                else
                {
                    // 放して成功を返す
                    grabbedObject.Released();
                    grabController.Remove(grabbedObject);
                    return TaskStatus.Success;
                }
            }
            return TaskStatus.Running;
        }
    }
}