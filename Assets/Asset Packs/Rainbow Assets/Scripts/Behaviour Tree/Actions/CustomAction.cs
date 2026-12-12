using RainbowAssets.Utils;
using UnityEngine;

namespace RainbowAssets.BehaviourTree
{
    public class CustomAction : ActionNode
    {
        [SerializeField] Action[] onEnterActions;
        [SerializeField] Action[] onTickActions;
        [SerializeField] Action[] onExitActions;
        [SerializeField] StatusCondition[] statusConditions;

        [System.Serializable]
        class StatusCondition
        {
            public Status status;
            public Condition condition;
        }

        Status CheckStatus()
        {
            foreach (var statusCondition in statusConditions)
            {
                bool success = statusCondition.condition.Check(controller.GetPredicateEvaluators());

                if (success)
                {
                    return statusCondition.status;
                }
            }

            return Status.Running;
        }

        void PerformActions(Action[] actions)
        {
            foreach (var action in actions)
            {
                action.PerformAction(controller.GetActionPerformers());
            }
        }

        protected override void OnEnter()
        {
            PerformActions(onEnterActions);
        }

        protected override Status OnTick()
        {
            PerformActions(onTickActions);

            return CheckStatus();
        }

        protected override void OnExit()
        {
            PerformActions(onExitActions);
        }
    }
}
