using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor.Experimental.GraphView;
using System.Collections.Generic;

namespace RainbowAssets.BehaviourTree.Editor
{
    [UxmlElement("BehaviourTreeView")]
    public partial class BehaviourTreeView : GraphView
    {
        BehaviourTree behaviourTree;
        BehaviourTreeController behaviourTreeController;
        
        public BehaviourTreeView()
        {
            StyleSheet styleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(BehaviourTreeEditor.path + "BehaviourTreeEditor.uss");
            styleSheets.Add(styleSheet);

            Insert(0, new GridBackground());

            this.AddManipulator(new ContentZoomer());
            this.AddManipulator(new ContentDragger());
            this.AddManipulator(new SelectionDragger());
            this.AddManipulator(new RectangleSelector());

            Undo.undoRedoPerformed += OnUndoRedo;
        }

        public void Refresh(BehaviourTree behaviourTree)
        {
            this.behaviourTree = behaviourTree;
            behaviourTreeController = null;

            if (behaviourTree != null)
            {
                behaviourTree.EnsureNodesRegistered();
            }

            graphViewChanged -= OnGraphViewChanged;

            DeleteElements(graphElements);

            graphViewChanged += OnGraphViewChanged;

            if (behaviourTree != null)
            {
                foreach (var node in behaviourTree.GetNodes())
                {
                    CreateNodeView(node);
                }

                foreach (var node in behaviourTree.GetNodes())
                {
                    foreach (var child in behaviourTree.GetChildren(node))
                    {
                        if (child == null)
                        {
                            continue;
                        }

                        CreateEdge(node, child);
                    }
                }
            }
        }

        public void Refresh(BehaviourTree behaviourTree, BehaviourTreeController controller)
        {
            Refresh(behaviourTree);
            behaviourTreeController = controller;
        }

        public void DrawStatus()
        {
            foreach (var node in nodes)
            {
                if (node is NodeView nodeView)
                {
                    nodeView.DrawStatus(behaviourTreeController);
                }
            }
        }

        public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
        {
            var compatiblePorts = new List<Port>();

            foreach (var endPort in ports)
            {
                if (endPort.direction == startPort.direction)
                {
                    continue;
                }

                if (endPort.node == startPort.node)
                {
                    continue;
                }

                compatiblePorts.Add(endPort);
            }

            return compatiblePorts;
        }

        public override void BuildContextualMenu(ContextualMenuPopulateEvent evt)
        {
            if (!Application.isPlaying)
            {
                base.BuildContextualMenu(evt);

                var nodeTypes = TypeCache.GetTypesDerivedFrom<Node>();

                foreach (var type in nodeTypes)
                {
                    if (type.IsAbstract)
                    {
                        continue;
                    }

                    if (type == typeof(RootNode))
                    {
                        continue;
                    }

                    Vector2 mousePosition = viewTransform.matrix.inverse.MultiplyPoint(evt.localMousePosition);

                    evt.menu.AppendAction($"Create Node/{type.Name} ({type.BaseType.Name})", a => CreateNode(type, mousePosition));
                }
            }
        }

        NodeView GetNodeView(string nodeID)
        {
            return GetNodeByGuid(nodeID) as NodeView;
        }

        void CreateNodeView(Node node)
        {
            NodeView nodeView = new(node);
            AddElement(nodeView);
        }

        void CreateNode(Type type, Vector2 position)
        {
            Node newNode = behaviourTree.CreateNode(type, position);
            CreateNodeView(newNode);
        }

        void RemoveNode(NodeView nodeView)
        {
            behaviourTree.RemoveNode(nodeView.GetNode());
        }

        void CreateEdge(Node parent, Node child)
        {
            NodeView parentView = GetNodeView(parent.GetUniqueID());
            NodeView childView = GetNodeView(child.GetUniqueID());

            if (parentView == null || childView == null)
            {
                Debug.LogError($"Unable to draw behaviour tree edge: parent '{parent.name}' or child '{child.name}' is missing from the graph.");
                return;
            }

            Edge edge = parentView.ConnectTo(childView);
            if (edge != null)
            {
                AddElement(edge);
            }
        }

        void AddChild(Edge edge)
        {
            NodeView parentView = edge.output.node as NodeView;
            NodeView childView = edge.input.node as NodeView;

            Node parentNode = parentView.GetNode();
            Node childNode = childView.GetNode();

            if (parentNode is DecoratorNode decoratorNode)
            {
                decoratorNode.SetChild(childNode);
            }

            if (parentNode is CompositeNode compositeNode)
            {
                compositeNode.AddChild(childNode);
            }
        }

        void RemoveChild(Edge edge)
        {
            NodeView parentView = edge.output.node as NodeView;
            NodeView childView = edge.input.node as NodeView;

            Node parentNode = parentView.GetNode();
            Node childNode = childView.GetNode();

            if (parentNode is DecoratorNode decoratorNode)
            {
                decoratorNode.UnsetChild();
            }

            if (parentNode is CompositeNode compositeNode)
            {
                compositeNode.RemoveChild(childNode);
            }
        }

        GraphViewChange OnGraphViewChanged(GraphViewChange graphViewChange)
        {
            if (graphViewChange.edgesToCreate != null)
            {
                foreach (var edge in graphViewChange.edgesToCreate)
                {
                    AddChild(edge);
                }
            }

            if (graphViewChange.elementsToRemove != null)
            {
                foreach(var element in graphViewChange.elementsToRemove)
                {
                    if (element is NodeView nodeView)
                    {
                        RemoveNode(nodeView);
                    }
                    else if (element is Edge edge)
                    {
                        RemoveChild(edge);
                    }
                }
            }

            if (graphViewChange.movedElements != null)
            {
                foreach (var node in nodes)
                {
                    if (node is NodeView nodeView)
                    {
                        nodeView.SortChildren();
                    }
                }
            }

            return graphViewChange;
        }

        void OnUndoRedo()
        {
            Refresh(behaviourTree);
        }
    }
}
