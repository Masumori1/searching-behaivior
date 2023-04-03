using BehaviorDesigner.Runtime;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using VGent;
using System.Linq;
using static GoalManager;
using SimpleStateMachine;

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
        [SerializeField]
        private TargetObject target;

        public ActionTargetOutputNodeBase grabAction;
        public ActionTargetOutputNodeBase releaseAction;

        private GrabController grabController;
        static float releaseExpTime = 0.5f;

        public override void OnAwake()
        {
            base.OnAwake();
            ResetStatus();
          
            grabController = GameObject.Find("GoalManager").GetComponent<GrabController>();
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

                    nodes[0] = releaseAction;
                    nowStatus = STATUS.BEFORE_MOVE;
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
            grabbing = wantToGrab;

            if (grabbing)
            {
                // 最初に行う動作をgrabActionに設定する
                nodes = new ActionTargetOutputNodeBase[1];
                nodes[0] = grabAction;
            }
            else
            {
                // 最初に行う動作をreleaseActionに設定する
                nodes = new ActionTargetOutputNodeBase[1];
                nodes[0] = releaseAction;
            }
            base.ResetStatus();
        }
    }
}