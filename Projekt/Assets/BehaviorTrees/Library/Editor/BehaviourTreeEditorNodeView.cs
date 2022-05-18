using System;
using UnityEngine;
using UnityEditor.Experimental.GraphView;
public class BehaviourTreeEditorNodeView : UnityEditor.Experimental.GraphView.Node
{
    public readonly Node node;
    private Port inputPort;
    private Port outputPort;

    public BehaviourTreeEditorNodeView(Node node)
    {
        this.node = node;
        title = node.name;
        viewDataKey = node.guid;
        style.left = node.viewPosition.x;
        style.top = node.viewPosition.y;

        CreateEnteringPorts();
        CreateOutgoingPorts();
    }

    private void CreateEnteringPorts()
    {
        inputPort = node switch
        {
            ActionNode => InstantiatePort(Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(bool)),
            CompositeNode => InstantiatePort(Orientation.Horizontal, Direction.Input, Port.Capacity.Single,
                typeof(bool)),
            DecoratorNode => InstantiatePort(Orientation.Horizontal, Direction.Input, Port.Capacity.Single,
                typeof(bool)),
            _ => inputPort
        };

        if (inputPort != null)
        {
            inputPort.portName = "In";
            inputContainer.Add(inputPort);
        }
    }
    
    private void CreateOutgoingPorts()
    {
        outputPort = node switch
        {
            ActionNode => outputPort,
            CompositeNode => InstantiatePort(Orientation.Horizontal, Direction.Output, Port.Capacity.Multi,
                typeof(bool)),
            DecoratorNode => InstantiatePort(Orientation.Horizontal, Direction.Output, Port.Capacity.Single,
                typeof(bool)),
            _ => outputPort
        };
        
        if (outputPort != null)
        {
            outputPort.portName = "Out";
            inputContainer.Add(outputPort);
        }
    }

    public override void SetPosition(Rect newPos)
    {
        base.SetPosition(newPos);
        node.viewPosition.x = newPos.xMin;
        node.viewPosition.y = newPos.yMin;
    }

    public sealed override string title
    {
        get => base.title;
        set => base.title = value;
    }
}
