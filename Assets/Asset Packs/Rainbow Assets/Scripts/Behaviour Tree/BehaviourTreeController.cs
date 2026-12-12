using RainbowAssets.Utils;
using UnityEngine;

namespace RainbowAssets.BehaviourTree
{
    public class BehaviourTreeController : MonoBehaviour
    {
        [SerializeField] BehaviourTree behaviourTree;
        IPredicateEvaluator[] predicateEvaluators;
        IActionPerformer[] actionPerformers;

        public BehaviourTree GetBehaviourTree()
        {
            return behaviourTree;
        }

        public IPredicateEvaluator[] GetPredicateEvaluators()
        {
            return predicateEvaluators;
        }

        public IActionPerformer[] GetActionPerformers()
        {
            return actionPerformers;
        }

        void Awake()
        {
            predicateEvaluators = GetComponents<IPredicateEvaluator>();
            actionPerformers = GetComponents<IActionPerformer>();

            if (behaviourTree != null)
            {
                behaviourTree.Bind(this);
            }
        }

        void Start()
        {
            if (behaviourTree != null)
            {
                behaviourTree.Bind(this);
            }
        }

        void Update()
        {
            if (behaviourTree != null)
            {
                behaviourTree.Tick(this);
            }
        }
    }
}
