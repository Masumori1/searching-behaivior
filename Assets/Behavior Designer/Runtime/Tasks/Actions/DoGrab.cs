using UnityEngine;
using VGent;

namespace BehaviorDesigner.Runtime.Tasks
{
    /*
     * nodesにある動作は行わない
     * grabActionに入る動作後掴めるか判定する
     * 掴める場合はバネを設置して終了
     * 掴めなければ放す動作をして終了
     */
    public class DoGrab : DoAction
    {
        [SerializeField]
        private bool wantToGrab;
        private bool grabbing;

        public ActionTargetOutputNodeBase grabAction;
        public ActionTargetOutputNodeBase releaseAction;

        private GrabbedObject target;

        private GrabController grabController;
        static float releaseExpTime = 0.5f;

        public override void OnAwake()
        {
            base.OnAwake();
            ResetStatus();

            // TODO
            // 実際の位置で合わせてしまっているので、これを記憶上の位置に合わせたい
            // 記憶の方の環境が整ったら変える
            if (perceptionObject == null)
            {
                // 動作対象も掴む対象もわからないのでデバッグを残す
                Debug.Log("掴む/放す対象がありません");
            }
            else
            {
                target = perceptionObject.GetComponent<GrabbedObject>();
                if (target == null)
                {
                    Debug.Log("PerceptionObjectにTargetObjectクラスが入っていません");
                }
                else
                {
                    if (grabAction != null)
                    {
                        ActionTargetGraph graph1 = (ActionTargetGraph)grabAction.graph;
                        graph1.SetInput<GameObject>(grabAction.name, target.gameObject);
                    }
                    ActionTargetGraph graph2 = (ActionTargetGraph)releaseAction.graph;
                    graph2.SetInput<GameObject>(releaseAction.name, target.gameObject);
                }
            }

            // TODO
            // GrabControllerの取得方法これで良いか悩む
            grabController = this.gameObject.GetComponent<GrabController>();
        }

        public override TaskStatus OnUpdate()
        {
            if (grabbing)
            {
                if (base.OnUpdate() == TaskStatus.Success)
                {
                    // 掴めるか判断
                    if (target.Grabed())
                    {
                        grabController.Add(target);
                        return TaskStatus.Success;
                    }

                    // 放す動作を開始するための準備
                    grabbing = false;

                    action = releaseAction;
                    nowStatus = STATUS.BEFORE_MOVE;
                }
                else if (nowStatus == STATUS.BEFORE_MOVE)
                {
                    base.OnUpdate();
                }
            }
            else
            {
                if (base.OnUpdate() == TaskStatus.Success)
                {
                    // 掴みたかったのであれば失敗
                    if (wantToGrab)
                    {
                        return TaskStatus.Failure;
                    }
                    // 放したかったのなら成功
                    else
                    {
                        target.Released();
                        grabController.Remove(target);
                        return TaskStatus.Success;
                    }
                }
            }
            return TaskStatus.Running;
        }

        public override float Duration ()
        {
            // 掴むのに成功した場合と失敗した場合の時間の平均をdurationとし、
            // それと動作実行時間の差を返す
            // 掴み損なった後にどれだけかかるかはわからないので、定数であらかじめ適当に決めておく
            if (wantToGrab && grabbing)
            {
                return actionTime + releaseExpTime - movingTime;
            }
            return actionTime - movingTime;
        }

        public override void ResetStatus ()
        {
            base.ResetStatus();
            grabbing = wantToGrab;

            if (grabbing)
            {
                // 最初に行う動作をgrabActionに設定する
                action = grabAction;
            }
            else
            {
                // 最初に行う動作をreleaseActionに設定する
                action = releaseAction;
            }
        }
    }
}