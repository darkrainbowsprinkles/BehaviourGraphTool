using System.Collections.Generic;
using RainbowAssets.Utils;
using UnityEditor;
using UnityEngine;

namespace RainbowAssets.BehaviourTree
{
    public abstract class CompositeNode : Node
    {
        [SerializeField] Condition abortCondition;
        [HideInInspector, SerializeField] List<Node> children = new();

        public IEnumerable<Node> GetChildren()
        {
            return children;
        }

        public override void Bind(BehaviourTreeController controller)
        {
            base.Bind(controller);
            GetRuntimeState(controller).childOrder = new List<Node>(children);
        }

        protected Node GetRuntimeChild(BehaviourTreeController controller, int index)
        {
            List<Node> childOrder = GetRuntimeState(controller).childOrder;
            return childOrder[index];
        }

        protected int GetRuntimeChildCount(BehaviourTreeController controller)
        {
            return GetRuntimeState(controller).childOrder.Count;
        }

        protected void SortRuntimeChildrenByPriority(BehaviourTreeController controller)
        {
            GetRuntimeState(controller).childOrder.Sort(ComparePriority);
        }

        protected void ShuffleRuntimeChildren(BehaviourTreeController controller)
        {
            List<Node> childOrder = GetRuntimeState(controller).childOrder;
            int currentChild = childOrder.Count;
            while(currentChild > 1)
            {
                currentChild--;
                int randomIndex = new System.Random().Next(currentChild + 1);
                Node randomNode = childOrder[randomIndex];
                childOrder[randomIndex] = childOrder[currentChild];
                childOrder[currentChild] = randomNode;
            }
        }
        public Node GetChild(int index)
        {
            return children[index];
        }

        public void SortChildrenByPosition()
        {
            children.Sort(ComparePosition);
        }

        public void SortChildrenByPriority()
        {
            children.Sort(ComparePriority);
        }

        public void ShuffleChildren()
        {
            int currentChild = children.Count;
            while(currentChild > 1)
            {
                currentChild--;
                int randomIndex = new System.Random().Next(currentChild + 1);
                Node randomNode = children[randomIndex];
                children[randomIndex] = children[currentChild];
                children[currentChild] = randomNode;
            }
        }

        public override void Abort(BehaviourTreeController controller)
        {
            foreach(var child in children)
            {
                child.Abort(controller);
            }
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

        public void AddChild(Node child)
        {
            Undo.RecordObject(this, "Child added");
            children.Add(child);
            EditorUtility.SetDirty(this);
        }

        public void RemoveChild(Node childToRemove)
        {
            Undo.RecordObject(this, "Child removed");
            children.Remove(childToRemove);
            EditorUtility.SetDirty(this);
        }
    #endif

        int ComparePosition(Node leftNode, Node rightNode)
        {
            return leftNode.GetPosition().x < rightNode.GetPosition().x ? -1 : 1;
        }

        int ComparePriority(Node leftNode, Node rightNode)
        {
            return leftNode.GetPriority() < rightNode.GetPriority() ? 1 : -1;
        }
    }
}
