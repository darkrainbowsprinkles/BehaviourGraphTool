using System.Linq;

namespace RainbowAssets.BehaviourTree.Composites
{
public class Sequence : CompositeNode
    {
        protected override void OnEnter()
        {
            GetRuntimeState(controller).currentChildIndex = 0;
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
                    runtimeState.currentChildIndex++;
                    break;

                case Status.Failure:
                    return Status.Failure;
            }

            if (runtimeState.currentChildIndex >= GetRuntimeChildCount(controller))
            {
                return Status.Success;
            }

            return Status.Running;
        }

        protected override void OnExit() { }
    }
}
