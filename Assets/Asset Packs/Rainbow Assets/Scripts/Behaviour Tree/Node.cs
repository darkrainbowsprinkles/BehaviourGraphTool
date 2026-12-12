using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace RainbowAssets.BehaviourTree
{
    public abstract class Node : ScriptableObject
    {
        [SerializeField] int priority;
        [SerializeField] string description;
        [HideInInspector, SerializeField] string uniqueID;
        [HideInInspector, SerializeField] Vector2 position;
        [System.NonSerialized] Dictionary<BehaviourTreeController, RuntimeState> runtimeStates = new();
        protected BehaviourTreeController controller;

        protected class RuntimeState
        {
            public Status status = Status.Running;
            public bool started;
            public int currentChildIndex;
            public List<Node> childOrder;
        }

        public virtual void Bind(BehaviourTreeController controller)
        {
            if (runtimeStates == null)
            {
                runtimeStates = new();
            }

            if (!runtimeStates.ContainsKey(controller))
            {
                runtimeStates.Add(controller, new RuntimeState());
            }
        }

        public string GetUniqueID()
        {
            return uniqueID;
        }

        public void SetUniqueID(string uniqueID)
        {
            this.uniqueID = uniqueID;
        }

        public string GetDescription()
        {
            return description;
        }

        public Vector2 GetPosition()
        {
            return position;
        }

        public Status GetStatus(BehaviourTreeController controller)
        {
            return GetRuntimeState(controller).status;
        }

        public bool IsRunning(BehaviourTreeController controller)
        {
            RuntimeState runtimeState = GetRuntimeState(controller);
            return runtimeState.started && runtimeState.status == Status.Running;
        }

        public int GetPriority()
        {
            return priority;
        }

    #if UNITY_EDITOR

        public void SetPosition(Vector2 position)
        {
            Undo.RecordObject(this, "Node Moved");
            this.position = position;
            EditorUtility.SetDirty(this);
        }
    #endif

        public virtual void Abort(BehaviourTreeController controller)
        {
            this.controller = controller;
            RuntimeState runtimeState = GetRuntimeState(controller);
            runtimeState.started = false;
            runtimeState.status = Status.Failure;
        }

        public virtual Status Tick(BehaviourTreeController controller)
        {
            this.controller = controller;
            RuntimeState runtimeState = GetRuntimeState(controller);

            if (!runtimeState.started)
            {
                OnEnter();
                runtimeState.started = true;
            }

            runtimeState.status = OnTick();

            if (runtimeState.status == Status.Success || runtimeState.status == Status.Failure)
            {
                OnExit();
                runtimeState.started = false;
            }

            return runtimeState.status;
        }

        protected RuntimeState GetRuntimeState(BehaviourTreeController controller)
        {
            if (runtimeStates == null)
            {
                runtimeStates = new();
            }

            if (!runtimeStates.TryGetValue(controller, out RuntimeState runtimeState))
            {
                runtimeState = new RuntimeState();
                runtimeStates.Add(controller, runtimeState);
            }

            return runtimeState;
        }

        protected abstract void OnEnter();

        protected abstract Status OnTick();

        protected abstract void OnExit();
    }
}
