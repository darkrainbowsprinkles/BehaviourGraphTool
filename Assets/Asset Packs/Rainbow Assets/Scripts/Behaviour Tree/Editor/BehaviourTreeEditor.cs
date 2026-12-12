using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine.UIElements;

namespace RainbowAssets.BehaviourTree.Editor
{
    public class BehaviourTreeEditor : EditorWindow
    {
        public const string path = "Assets/Asset Packs/Rainbow Assets/Scripts/Behaviour Tree/Editor/";
        BehaviourTreeView behaviourTreeView;

        [MenuItem("Tools/Behaviour Graph")]
        public static void ShowWindow()
        {
            GetWindow(typeof(BehaviourTreeEditor), false, "Behaviour Graph");
        }
        [OnOpenAsset]
        public static bool OnBehaviourTreeOpened(int instanceID, int line)
        {
            BehaviourTree behaviourTree = EditorUtility.EntityIdToObject((UnityEngine.EntityId)instanceID) as BehaviourTree;

            if (behaviourTree != null)
            {
                ShowWindow();
                return true;
            }

            return false;
        }

        void CreateGUI()
        {
            VisualElement root = rootVisualElement;

            VisualTreeAsset visualTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(path + "BehaviourTreeEditor.uxml");
            visualTree.CloneTree(root);

            behaviourTreeView = root.Q<BehaviourTreeView>();
        }

        void OnSelectionChange()
        {
            BehaviourTree behaviourTree = Selection.activeObject as BehaviourTree;

            if (Selection.activeGameObject)
            {
                if (Selection.activeGameObject.TryGetComponent<BehaviourTreeController>(out var controller))
                {
                    behaviourTree = controller.GetBehaviourTree();
                }
            }

            if (behaviourTree != null)
            {
                if (Selection.activeGameObject &&
                    Selection.activeGameObject.TryGetComponent<BehaviourTreeController>(out var controller))
                {
                    behaviourTreeView.Refresh(behaviourTree, controller);
                }
                else
                {
                    behaviourTreeView.Refresh(behaviourTree);
                }
            }
        }

        void OnEnable()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        void OnDisable()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        }

        void OnPlayModeStateChanged(PlayModeStateChange change)
        {
            if (behaviourTreeView != null)
            {
                if (change == PlayModeStateChange.EnteredEditMode)
                {
                    OnSelectionChange();
                }

                if (change == PlayModeStateChange.EnteredPlayMode)
                {
                    OnSelectionChange();
                }
            }
        }

        void OnInspectorUpdate()
        {
            behaviourTreeView?.DrawStatus();
        }
    }
}
