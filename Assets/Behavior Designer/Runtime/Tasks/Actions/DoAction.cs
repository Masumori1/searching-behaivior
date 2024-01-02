using UnityEngine;
using System.Collections;
using VGent;
using SimpleStateMachine;
using SprCs;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks
{
    public class DoAction : DoBase, NodeInterface
    {
        public override TaskStatus OnUpdate()
        {
            // 終了条件があり、それを満たしていれば成功とする
            if (IfSatisfyEndConditions())
            {
                Debug.Log("Skip " + FriendlyName);
                return TaskStatus.Success;
            }

            if (base.OnUpdate() == TaskStatus.Success)
            {
                // 終了条件を満たしている場合だけSuccessが返ってくるので、ここでもSuccess
                return TaskStatus.Success;
            }

            // モーション終了時に成功・失敗を判定する
            if (nowStatus == STATUS.AFTER_MOVE)
            {
                if (IfSatisfyEndConditions())
                {
                    // 終了条件が無いか全て満たしていれば成功
                    OnSuccess();
                    return TaskStatus.Success;
                }
                else
                {
                    // 終了条件があるが満たされていなければ失敗
                    OnFailure();
                    return TaskStatus.Failure;
                }
            }


            return TaskStatus.Running;      // 動作中を返し続行する
        }
    }
}