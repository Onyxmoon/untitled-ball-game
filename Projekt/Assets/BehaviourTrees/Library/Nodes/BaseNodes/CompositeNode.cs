using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public abstract class CompositeNode : Node
{
    public List<Node> children = new List<Node>();

    public override Node Clone()
    {
        var node = Instantiate(this);
        node.children = children.ConvertAll(child => child.Clone());
        return node;
    }
}
