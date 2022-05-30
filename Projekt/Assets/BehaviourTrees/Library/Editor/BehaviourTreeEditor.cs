using System;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor.UIElements;


public class BehaviourTreeEditor : EditorWindow
{
    private BehaviourTreeEditorView _behaviourTreeEditorView;
    private BehaviourTreeInspectorView _behaviourTreeInspectorView;
    
    [MenuItem("Window/BehaviourTreeEditor/Open Editor ...")]
    public static void OpenEditorWindow()
    {
        var wnd = GetWindow<BehaviourTreeEditor>();
        wnd.titleContent = new GUIContent("BehaviourTreeEditor");
    }

    [OnOpenAsset]
    public static bool OnOpenAssetBehaviour(int instanceId, int lineNumber)
    {
        if (Selection.activeObject is not BehaviourTree) return false;
        OpenEditorWindow();
        return true;
    }

    public void CreateGUI()
    {
        // Each editor window contains a root VisualElement object
        var root = rootVisualElement;

        // Import UXML
        var visualTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/BehaviourTrees/Library/Editor/BehaviourTreeEditor.uxml");
        visualTree.CloneTree(root);

        // A stylesheet can be added to a VisualElement.
        // The style will be applied to the VisualElement and all of its children.
        var styleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/BehaviourTrees/Library/Editor/BehaviourTreeEditor.uss");
        root.styleSheets.Add(styleSheet);

        _behaviourTreeEditorView = root.Q<BehaviourTreeEditorView>();
        _behaviourTreeInspectorView = root.Q<BehaviourTreeInspectorView>();
        _behaviourTreeEditorView.OnNodeSelected = OnNodeSelectionChanged;
        
        OnSelectionChange();
    }

    #region Switch behaviour play mode / editor mode

    private void OnEnable()
    {
        // if crashed remove old delegate
        EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private void OnDisable()
    {
        EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
    }

    private void OnPlayModeStateChanged(PlayModeStateChange obj)
    {
        switch (obj)
        {
            case PlayModeStateChange.EnteredEditMode:
                OnSelectionChange();
                break;
            case PlayModeStateChange.ExitingEditMode:
                break;
            case PlayModeStateChange.EnteredPlayMode:
                OnSelectionChange();
                break;
            case PlayModeStateChange.ExitingPlayMode:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(obj), obj, null);
        }
    }

    #endregion

    #region Selection changes

    private void OnSelectionChange()
    {
        var tree = Selection.activeObject as BehaviourTree;
        
        if (!tree)
        {
            if (Selection.activeGameObject)
            {
                var executor = Selection.activeGameObject.GetComponent<BehaviourTreeExecutor>();
                if (executor)
                {
                    tree = executor.behaviourTree;
                }
            }
        }
        if (Application.isPlaying)
        {
            if (tree && _behaviourTreeEditorView != null)
            {
                _behaviourTreeEditorView.HydrateGraph(tree);
            }
        }
        else
        {
            if (tree && AssetDatabase.CanOpenAssetInEditor(tree.GetInstanceID()))
            {
                _behaviourTreeEditorView.HydrateGraph(tree);
            }
        }
    }

    private void OnNodeSelectionChanged(BehaviourTreeEditorNodeView nodeView)
    {
        _behaviourTreeInspectorView.UpdateSelection(nodeView);
    }

    #endregion

    #region Inspector

    private void OnInspectorUpdate()
    {
        _behaviourTreeEditorView?.UpdateNodeViewStates();
    }

    #endregion
}