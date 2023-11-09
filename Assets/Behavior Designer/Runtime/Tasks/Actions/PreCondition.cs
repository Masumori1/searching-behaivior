using UnityEngine;
using VGent;
/* 親の前提条件を最初の子ノードとして設定するためのノード
 * 親にそのまま書くことになって使わなくなった
namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskIcon("{SkinColor}PerformInterruptionIcon.png")]

    public class PreCondition : Action, NodeInterface
    {
        [SerializeField] private DoAction.PreCondition[] preConditions;
        [SerializeField] private float startTime;

        private Character character;

        private float activeTime = 0;

        public float StartTime ()
        {
            return startTime;
        }

        public float Duration ()
        {
            return float.MaxValue;
        }


        public override void OnAwake()
        {
            base.OnAwake();
            ResetStatus();
            character = (Character)this.Owner.GetVariable("Character").GetValue();
        }

        public override void OnStart()
        {
            base.OnStart();
            foreach (DoAction.PreCondition condition in preConditions)
            {
                character.AttentionController.AddList(condition.target, condition.belief);
            }
        }

        public override TaskStatus OnUpdate()
        {
            if (activeTime >= startTime)
            {
                if (IfSatisfyPreConditions())
                {
                    startTime = 0;  // やり直し時にまた待つことが無いよう0にする
                    return TaskStatus.Success;
                }
            }
            activeTime += Time.deltaTime;
            return TaskStatus.Running;
        }

        public override void OnEnd()
        {
            base.OnStart();
            foreach (DoAction.PreCondition condition in preConditions)
            {
                character.AttentionController.RemoveList(condition.target, condition.belief);
            }
        }

        public virtual void ResetStatus ()
        {
            // Debug.Log("Reset " + FriendlyName);
            activeTime = 0;
        }

        // 前提条件を満たしているか判定する
        private bool IfSatisfyPreConditions()
        {
            for (int i = 0; i < preConditions.Length; i++)
            {
                if (character.Memory.GetBelief(preConditions[i].target) < preConditions[i].belief)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
*/
