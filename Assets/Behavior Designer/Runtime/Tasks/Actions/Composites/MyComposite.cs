using UnityEngine;
namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("親オブジェクトにpreConditionsを付けたやつ")]
    [TaskIcon("{SkinColor}ParallelIcon.png")]
    public class MyComposite : Composite
    {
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
        }
    }
}