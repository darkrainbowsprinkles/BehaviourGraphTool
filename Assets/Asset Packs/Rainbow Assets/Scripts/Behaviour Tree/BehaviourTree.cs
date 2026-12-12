using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace RainbowAssets.BehaviourTree
{
    [CreateAssetMenu(menuName = "Rainbow Assets/New Behaviour Tree")]
    public class BehaviourTree : ScriptableObject, ISerializationCallbackReceiver
    {
        [HideInInspector, SerializeField] Node rootNode;
        [HideInInspector, SerializeField] List<Node> nodes = new();
        Vector2 rootNodeOffset = new(250, 0);

        public void Bind(BehaviourTreeController controller)
        {
            Traverse(rootNode, node => node.Bind(controller));
        }

        public IEnumerable<Node> GetNodes()
        {
            List<Node> allNodes = new();
            HashSet<Node> knownNodes = new();

            if (nodes != null)
            {
                foreach (Node node in nodes)
                {
                    if (node != null && knownNodes.Add(node))
                    {
                        allNodes.Add(node);
                    }
                }
            }

            Traverse(rootNode, node =>
            {
                if (knownNodes.Add(node))
                {
                    allNodes.Add(node);
                }
            });

            return allNodes;
        }

        public IEnumerable<Node> GetChildren(Node node)
        {
            if (node is CompositeNode compositeNode)
            {
                foreach(var child in compositeNode.GetChildren())
                {
                    yield return child;
                }
            }

            if (node is DecoratorNode decoratorNode)
            {
                yield return decoratorNode.GetChild();
            }
        }

        public Status Tick(BehaviourTreeController controller)
        {
            return rootNode.Tick(controller);
        }

    #if UNITY_EDITOR
        public void EnsureNodesRegistered()
        {
            if (nodes == null)
            {
                nodes = new List<Node>();
            }

            HashSet<Node> registeredNodes = new(nodes);
            bool updated = false;

            foreach (Node node in GetNodes())
            {
                if (registeredNodes.Add(node))
                {
                    nodes.Add(node);
                    updated = true;
                }
            }

            if (updated && AssetDatabase.GetAssetPath(this) != "")
            {
                EditorUtility.SetDirty(this);
            }
        }

        public Node CreateNode(Type type, Vector2 position)
        {
            Node newNode = MakeNode(type, position);
            Undo.RegisterCreatedObjectUndo(newNode, "Node Created");
            Undo.RecordObject(this, "Node Added");
            nodes.Add(newNode);
            return newNode;
        }

        public void RemoveNode(Node nodeToRemove)
        {
            Undo.RecordObject(this, "Node Removed");
            nodes.Remove(nodeToRemove);
            Undo.DestroyObjectImmediate(nodeToRemove);
        }

        Node MakeNode(Type type, Vector2 position)
        {
            Node newNode = CreateInstance(type) as Node;
            newNode.name = type.Name;
            newNode.SetUniqueID(Guid.NewGuid().ToString());
            newNode.SetPosition(position);
            return newNode;
        }
    #endif

        void Traverse(Node node, Action<Node> visiter)
        {
            Traverse(node, visiter, new HashSet<Node>());
        }

        void Traverse(Node node, Action<Node> visiter, HashSet<Node> visited)
        {
            if (node == null || !visited.Add(node))
            {
                return;
            }

            visiter.Invoke(node);
            foreach (var child in GetChildren(node))
            {
                Traverse(child, visiter, visited);
            }
        }

        void ISerializationCallbackReceiver.OnBeforeSerialize()
        {
    #if UNITY_EDITOR
            if (AssetDatabase.GetAssetPath(this) != "")
            {
                EnsureNodesRegistered();

                foreach (var node in nodes)
                {
                    if (AssetDatabase.GetAssetPath(node) == "")
                    {
                        AssetDatabase.AddObjectToAsset(node, this);
                    }
                }

                if (rootNode == null)
                {
                    rootNode = MakeNode(typeof(RootNode), rootNodeOffset);
                    nodes.Add(rootNode);
                }
            }
    #endif
        }

        void ISerializationCallbackReceiver.OnAfterDeserialize() { }
    }
}
