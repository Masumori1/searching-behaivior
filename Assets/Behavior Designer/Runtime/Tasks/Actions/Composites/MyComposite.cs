using UnityEngine;
using VGent;
namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("親オブジェクトにpreConditionsを付けたやつ")]
    [TaskIcon("{SkinColor}ParallelIcon.png")]
    public class MyComposite : Composite
    {
        Character character;
        protected MyComposite parent;
        public MyComposite Parent
        {
            get { return parent; }
            set { parent = value; }
        }
        [SerializeField] protected DoAction.PreCondition[] preConditions;
        public DoAction.PreCondition[] PreConditions
        {
            get { return preConditions; }
        }

        public override void OnAwake ()
        {
            // 子がMyCompositeかDoActionを継承していれば親としてこれをセットする
            foreach (Task child in Children)
            {
                MyComposite composite = child as MyComposite;
                if (composite != null)
                {
                    composite.Parent = this;
                }

                DoAction action = child as DoAction;
                if (action != null)
                {
                    action.Parent = this;
                }
            }
            character = (Character)this.Owner.GetVariable("Character").GetValue();
        }

        public override void OnStart()
        {
            base.OnStart();
            // 前提条件を注意モジュールに親条件のものとして伝える
            if (preConditions != null && preConditions.Length > 0)
            {
                foreach (DoAction.PreCondition cond in preConditions)
                {
                    character.AttentionController.AddParentList(cond.target, cond.belief);
                }
            }
        }

        public override void OnEnd ()
        {
            // 前提条件を注意モジュールに親条件のものとして伝える
            if (preConditions.Length > 0)
            {
                foreach (DoAction.PreCondition cond in preConditions)
                {
                    character.AttentionController.RemoveParentList(cond.target, cond.belief);
                }
            }
        }
    }
}