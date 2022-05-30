using System;
using UnityEditor;
using UnityEngine;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

public class BehaviourTreeEditorNodeView : UnityEditor.Experimental.GraphView.Node
{
    public Action<BehaviourTreeEditorNodeView> OnNodeSelected;
    public readonly Node node;
    public Port inputPorts;
    public Port outputPorts;

    public BehaviourTreeEditorNodeView(Node node) : base("Assets/BehaviourTrees/Library/Editor/BehaviourTreeNodeView.uxml")
    {
        this.node = node;
        title = node.name;
        viewDataKey = node.guid;
        style.left = node.viewPosition.x;
        style.top = node.viewPosition.y;

        CreateInputPorts();
        CreateOutputPorts();
        SetStyleTypeClasses();

        Label descriptionLabel = this.Q<Label>("description");
        descriptionLabel.bindingPath = "description";
        descriptionLabel.Bind(new SerializedObject(node));
    }
    
    public sealed override string title
    {
        get => base.title;
        set => base.title = value;
    }

    #region Port creation

    private void CreateInputPorts()
    {
        inputPorts = node switch
        {
            RootNode => null,
            ActionNode => InstantiatePort(Orientation.Vertical, UnityEditor.Experimental.GraphView.Direction.Input, Port.Capacity.Single, typeof(bool)),
            CompositeNode => InstantiatePort(Orientation.Vertical, UnityEditor.Experimental.GraphView.Direction.Input, Port.Capacity.Single,
                typeof(bool)),
            DecoratorNode => InstantiatePort(Orientation.Vertical, UnityEditor.Experimental.GraphView.Direction.Input, Port.Capacity.Single,
                typeof(bool)),
            _ => inputPorts
        };

        if (inputPorts != null)
        {
            inputPorts.portName = "";
            inputPorts.style.flexDirection = FlexDirection.Column;
            inputContainer.Add(inputPorts);
        }
    }
    
    private void CreateOutputPorts()
    {
        outputPorts = node switch
        {
            RootNode => InstantiatePort(Orientation.Vertical, UnityEditor.Experimental.GraphView.Direction.Output, Port.Capacity.Single,
                typeof(bool)),
            ActionNode => outputPorts,
            CompositeNode => InstantiatePort(Orientation.Vertical, UnityEditor.Experimental.GraphView.Direction.Output, Port.Capacity.Multi,
                typeof(bool)),
            DecoratorNode => InstantiatePort(Orientation.Vertical, UnityEditor.Experimental.GraphView.Direction.Output, Port.Capacity.Single,
                typeof(bool)),
            _ => outputPorts
        };
        
        if (outputPorts != null)
        {
            outputPorts.portName = "";
            outputPorts.style.flexDirection = FlexDirection.ColumnReverse;
            outputContainer.Add(outputPorts);
        }
    }

    #endregion

    #region Node view behaviour

    public override void SetPosition(Rect newPos)
    {
        base.SetPosition(newPos);
        Undo.RecordObject(node, "Behaviour Tree – Set Node position");
        node.viewPosition.x = newPos.xMin;
        node.viewPosition.y = newPos.yMin;
        EditorUtility.SetDirty(node);
    }

    public override void OnSelected()
    {
        base.OnSelected();
        OnNodeSelected?.Invoke(this);
    }
    
    private void SetStyleTypeClasses()
    {
        switch (node)
        {
            case RootNode rootNode:
                AddToClassList("rootNode");
                break;
            case ActionNode actionNode:
                AddToClassList("actionNode");
                break;
            case CompositeNode compositeNode:
                AddToClassList("compositeNode");
                break;
            case DecoratorNode decoratorNode:
                AddToClassList("decoratorNode");
                break;
        }
    }

    public void UpdateViewState()
    {
        // Remove class before update or when switch mode
        RemoveFromClassList("activeNode");
        RemoveFromClassList("failedNode");
        RemoveFromClassList("succeededNode");
        
        if (Application.isPlaying)
        {
            switch (node.state)
            {
                case Node.State.Active:
                    if (node.executed) AddToClassList("activeNode");
                    break;
                case Node.State.Failed:
                    AddToClassList("failedNode");
                    break;
                case Node.State.Succeeded:
                    AddToClassList("succeededNode");
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

    #endregion

    #region Help methods

    public void SortChildrenBasedOnTreePosition()
    {
        if (node is CompositeNode compositeNode)
        {
            compositeNode.children.Sort((left, right) => 
                left.viewPosition.x < right.viewPosition.x ? -1 : 1);
        }
        
    }

    #endregion
    
}
