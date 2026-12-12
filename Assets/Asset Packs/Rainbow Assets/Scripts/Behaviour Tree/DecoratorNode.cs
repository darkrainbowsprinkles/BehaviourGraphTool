using RainbowAssets.Utils;
using UnityEditor;
using UnityEngine;

namespace RainbowAssets.BehaviourTree
{
    public abstract class DecoratorNode : Node
    {
        [SerializeField] Condition abortCondition;
        [HideInInspector, SerializeField] Node child;

        public Node GetChild()
        {
            return child;
        }

        public override void Abort(BehaviourTreeController controller)
        {
            child.Abort(controller);
            base.Abort(controller);
        }

        public override Status Tick(BehaviourTreeController controller)
        {
            if(!abortCondition.IsEmpty() &&
            abortCondition.Check(controller.GetPredicateEvaluators()))
            {
                Abort(controller);
                return Status.Failure;
            }

            return base.Tick(controller);
        }

    #if UNITY_EDITOR

        public void SetChild(Node child)
        {
            Undo.RecordObject(this, "Child Set");
            this.child = child;
            EditorUtility.SetDirty(this);
        }

        public void UnsetChild()
        {
            Undo.RecordObject(this, "Child removed");
            child = null;
            EditorUtility.SetDirty(this);
        }
    #endif
    }
}
