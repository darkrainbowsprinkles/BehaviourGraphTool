using System.Linq;
using UnityEngine;

namespace RainbowAssets.BehaviourTree.Composites
{
public class Selector : CompositeNode
    {
        [SerializeField] SelectionType selectionType;

        enum SelectionType
        {
FirstToBeSuccessful,

            ByPriority,

            Random
        }

        void SetSelection()
        {
            switch (selectionType)
            {
                case SelectionType.FirstToBeSuccessful:
                    break;

                case SelectionType.ByPriority:
                    SortRuntimeChildrenByPriority(controller);
                    break;

                case SelectionType.Random:
                    ShuffleRuntimeChildren(controller);
                    break;
            }
        }

        protected override void OnEnter()
        {
            GetRuntimeState(controller).currentChildIndex = 0;

            SetSelection();
        }

        protected override Status OnTick()
        {
            RuntimeState runtimeState = GetRuntimeState(controller);
            Status currentStatus = GetRuntimeChild(controller, runtimeState.currentChildIndex).Tick(controller);

            switch (currentStatus)
            {
                case Status.Running:
                    return Status.Running;

                case Status.Success:
                    return Status.Success;

                case Status.Failure:
                    runtimeState.currentChildIndex++;
                    break;
            }

            if (runtimeState.currentChildIndex >= GetRuntimeChildCount(controller))
            {
                return Status.Failure;
            }

            return Status.Running;
        }

        protected override void OnExit() { }
    }

}
