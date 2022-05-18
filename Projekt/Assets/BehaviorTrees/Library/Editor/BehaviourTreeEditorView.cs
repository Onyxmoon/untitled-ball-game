using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine.UIElements;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class BehaviourTreeEditorView : GraphView
{
    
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
        
        var styleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/BehaviorTrees/Library/Editor/BehaviourTreeEditor.uss");
        this.styleSheets.Add(styleSheet);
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

    public void HydrateGraph(BehaviourTree tree)
    {
        _behaviourTree = tree;

        graphViewChanged -= OnGraphViewChanged;
        DeleteElements(graphElements);
        graphViewChanged += OnGraphViewChanged;
        
        _behaviourTree.nodes.ForEach(CreateNodeView);
    }

    private void CreateNode(System.Type type)
    {
        var node = _behaviourTree.CreateNode(type);
        CreateNodeView(node);
    }

    private void CreateNodeView(Node node)
    {
        var nodeView = new BehaviourTreeEditorNodeView(node);
        AddElement(nodeView);
    }

    public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
    {
        return ports.ToList()
            .Where(endPort => endPort.direction != startPort.direction && endPort.node != startPort.node).ToList();
    }

    private GraphViewChange OnGraphViewChanged(GraphViewChange graphViewChange)
    {
        graphViewChange.elementsToRemove?.ForEach(element =>
        {
            if (element is BehaviourTreeEditorNodeView nodeView)
            {
                _behaviourTree.DeleteNode(nodeView.node);
            }
        });

        return graphViewChange;
    }
    
}
