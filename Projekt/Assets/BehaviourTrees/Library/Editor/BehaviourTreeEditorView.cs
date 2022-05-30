using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine.UIElements;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class BehaviourTreeEditorView : GraphView
{
    public Action<BehaviourTreeEditorNodeView> OnNodeSelected;
    public new class UxmlFactory : UxmlFactory<BehaviourTreeEditorView, GraphView.UxmlTraits> { }
    
    
    private BehaviourTree _behaviourTree;
    public BehaviourTreeEditorView()
    {
        Insert(0, new GridBackground());
        
        // Manipulators for the graph
        this.AddManipulator(new ContentZoomer());
        this.AddManipulator(new ContentDragger());
        this.AddManipulator(new SelectionDragger());
        this.AddManipulator(new SelectionDropper());
        this.AddManipulator(new RectangleSelector());
        
        var styleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/BehaviourTrees/Library/Editor/BehaviourTreeEditor.uss");
        styleSheets.Add(styleSheet);

        Undo.undoRedoPerformed += OnUndoRedoPerformedBehaviour;
    }



    #region Create and hydrate UI

    public void HydrateGraph(BehaviourTree tree)
    {
        _behaviourTree = tree;

        graphViewChanged -= OnGraphViewChanged;
        DeleteElements(graphElements);
        graphViewChanged += OnGraphViewChanged;
        
        // Generate root node if needed
        _behaviourTree.rootNode ??= _behaviourTree.CreateNode(typeof(RootNode)) as RootNode;
        // Creates nodes for graph
        _behaviourTree.nodes.ForEach(CreateNodeView);
        // Create edges for graph
        _behaviourTree.nodes.ForEach(CreateEdgeView);
        
        // Save assets
        EditorUtility.SetDirty(_behaviourTree);
        AssetDatabase.SaveAssets();
    }
    
    public override void BuildContextualMenu(ContextualMenuPopulateEvent evt)
    {
        //base.BuildContextualMenu(evt);
        {
            var types = TypeCache.GetTypesDerivedFrom<ActionNode>();
            foreach (var type in types)
            {
                evt.menu.AppendAction($"[{type.BaseType?.Name}] {type.Name}", action => CreateNode(type));
            }
        }
        
        {
            var types = TypeCache.GetTypesDerivedFrom<CompositeNode>();
            foreach (var type in types)
            {
                evt.menu.AppendAction($"[{type.BaseType?.Name}] {type.Name}", action => CreateNode(type));
            }
        }
        
        {
            var types = TypeCache.GetTypesDerivedFrom<DecoratorNode>();
            foreach (var type in types)
            {
                evt.menu.AppendAction($"[{type.BaseType?.Name}] {type.Name}", action => CreateNode(type));
            }
        }
    }
    
    private GraphViewChange OnGraphViewChanged(GraphViewChange graphViewChange)
    {
        graphViewChange.elementsToRemove?.ForEach(element =>
        {
            switch (element)
            {
                case BehaviourTreeEditorNodeView nodeView:
                    _behaviourTree.DeleteNode(nodeView.node);
                    break;
                case Edge edge:
                {
                    if (edge.output.node is not BehaviourTreeEditorNodeView parentView) 
                        throw new ArgumentNullException(nameof(parentView));
                    if (edge.input.node is not BehaviourTreeEditorNodeView childView) 
                        throw new ArgumentNullException(nameof(childView));

                    _behaviourTree.RemoveChild(parentView.node, childView.node);
                    break;
                }
            }
        });
        
        graphViewChange.edgesToCreate?.ForEach(edge =>
        {
            if (edge.output.node is not BehaviourTreeEditorNodeView parentView) 
                throw new ArgumentNullException(nameof(parentView));
            if (edge.input.node is not BehaviourTreeEditorNodeView childView) 
                throw new ArgumentNullException(nameof(childView));

            _behaviourTree.AddChild(parentView.node, childView.node);
        });

        if (graphViewChange.movedElements != null)
        {
            nodes.ForEach(n =>
            {
                var nodeView = n as BehaviourTreeEditorNodeView;
                nodeView?.SortChildrenBasedOnTreePosition();
            });
        }

        return graphViewChange;
    }

    #endregion

    #region Tree graph behaviour

    public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
    {
        return ports.ToList()
            .Where(endPort => endPort.direction != startPort.direction && endPort.node != startPort.node).ToList();
    }
    
    private void OnUndoRedoPerformedBehaviour()
    {
        // Rebuild graph
        HydrateGraph(_behaviourTree);
        // Saved changes to asset database
        AssetDatabase.SaveAssets();
    }

    public void UpdateNodeViewStates()
    {
        nodes.ForEach(n =>
        {
            var view = n as BehaviourTreeEditorNodeView;
            view?.UpdateViewState();
        });
    }

    #endregion

    #region Node and edge creation

    private void CreateNode(Type type)
    {
        var node = _behaviourTree.CreateNode(type);
        CreateNodeView(node);
    }

    private void CreateNodeView(Node node)
    {
        var nodeView = new BehaviourTreeEditorNodeView(node)
        {
            OnNodeSelected = OnNodeSelected
        };
        AddElement(nodeView);
    }
    
    private void CreateEdgeView(Node node)
    {
        var parentView = FindNodeView(node);
        var children = _behaviourTree.GetChildren(node);
        children.ForEach(child =>
        {
            var childView = FindNodeView(child);
            var edge = parentView.outputPorts.ConnectTo(childView.inputPorts);
            AddElement(edge);
        });
    }

    #endregion

    #region Help methods

    private BehaviourTreeEditorNodeView FindNodeView(Node node)
    {
        return GetNodeByGuid(node.guid) as BehaviourTreeEditorNodeView;
    }

    #endregion
    
    

    
    
}
