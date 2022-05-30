using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CreateAssetMenu]
public class BehaviourTree : ScriptableObject
{
    public Node rootNode;
    public Node.State treeState = Node.State.Active;
    public List<Node> nodes = new ();
    public GameObject gameObject;

    public Node.State Update()
    {
        if (rootNode.state == Node.State.Active)
        {
            treeState = rootNode.Update();
        }

        return treeState;
    }

    public Node CreateNode(System.Type type)
    {
        var node = CreateInstance(type) as Node;
        node!.name = type.Name;
        node!.guid = GUID.Generate().ToString();
        
        Undo.RecordObject(this, "Behaviour Tree – Created node");
        nodes.Add(node!);
        
        // Only allowed to add nodes while editing
        if (!Application.isPlaying)
        {
            AssetDatabase.AddObjectToAsset(node!, this);
        }
        
        Undo.RegisterCreatedObjectUndo(node, "Behaviour Tree – Created node");
        AssetDatabase.SaveAssets();
        return node!;
    }

    public void DeleteNode(Node node)
    {
        Undo.RecordObject(this, "Behaviour Tree – Deleted node");
        nodes.Remove(node);
        //AssetDatabase.RemoveObjectFromAsset(node);
        Undo.DestroyObjectImmediate(node);
        AssetDatabase.SaveAssets();
    }

    public void AddChild(Node parent, Node child)
    {
        Undo.RecordObject(parent, "Behaviour Tree – Added child");
        switch (parent)
        {
            case RootNode parentRootNode:
                parentRootNode.child = child; break;
            case DecoratorNode parentDecoratorNode:
                parentDecoratorNode.child = child; break;
            case CompositeNode parentCompositeNode:
                parentCompositeNode.children.Add(child); break;
            default:
                throw new ArgumentOutOfRangeException(nameof(parent));
        }
        EditorUtility.SetDirty(parent);
    }
    
    public void RemoveChild(Node parent, Node child)
    {
        Undo.RecordObject(parent, "Behaviour Tree – Removed child");
        switch (parent)
        {
            case RootNode parentRootNode:
                parentRootNode.child = null; break;
            case DecoratorNode parentDecoratorNode:
                parentDecoratorNode.child = null; break;
            case CompositeNode parentCompositeNode:
                parentCompositeNode.children.Remove(child); break;
            default:
                throw new ArgumentOutOfRangeException(nameof(parent));
        }
        EditorUtility.SetDirty(parent);
    }
    
    public List<Node> GetChildren(Node parent)
    {
        return parent switch
        {
            RootNode parentRootNode => parentRootNode.child
                ? new List<Node> {parentRootNode.child}
                : new List<Node>(),
            DecoratorNode parentDecoratorNode => parentDecoratorNode.child
                ? new List<Node> {parentDecoratorNode.child}
                : new List<Node>(),
            CompositeNode parentCompositeNode => parentCompositeNode.children ?? new List<Node>(),
            _ => new List<Node>()
        };
    }

    private void TreeTraverse(Node node, Action<Node> visitor)
    {
        if (node)
        {
            if (gameObject)
            {
                node.gameObject = gameObject;
            }
            visitor.Invoke(node);
            var children = GetChildren(node);
            children.ForEach((c) => TreeTraverse(c, visitor));
        }
    }
    
    public BehaviourTree Clone()
    {
        var tree = Instantiate(this);
        tree.rootNode = tree.rootNode.Clone();
        tree.nodes = new List<Node>();
        TreeTraverse(tree.rootNode, (n) =>
        {
            tree.nodes.Add(n);
        });
        return tree;
    }
}
