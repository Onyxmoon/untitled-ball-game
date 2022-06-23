/*
 * Inspiration from:
 * Petter Ögren – What is a Behavior Tree and How do they work? (https://www.youtube.com/watch?v=DCZJUvTQV5Q&ab_channel=Petter%C3%96gren)
 * GameDevChef – AI in Unity Turorial. Behavior Trees. (https://www.youtube.com/watch?v=F-3nxJ2ANXg&ab_channel=GameDevChef)
 * Mina Pêcheux – Create an AI with behaviour trees(https://www.youtube.com/watch?v=aR6wt5BlE-E&t=596s&ab_channel=MinaP%C3%AAcheux)
 * opsive – Behavior Tree Basics: What is a Behavior Tree? (https://www.youtube.com/watch?v=PuLuwzgYB4g&ab_channel=opsive)
 */

using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
/// <summary>
/// @Author Philipp Borucki
/// </summary>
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

    #if UNITY_EDITOR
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
    #endif
    
    #if UNITY_EDITOR
    public void DeleteNode(Node node)
    {
        Undo.RecordObject(this, "Behaviour Tree – Deleted node");
        nodes.Remove(node);
        Undo.DestroyObjectImmediate(node);
        AssetDatabase.SaveAssets();
    }
    #endif

    public void AddChild(Node parent, Node child)
    {
        #if UNITY_EDITOR
            Undo.RecordObject(parent, "Behaviour Tree – Added child");
        #endif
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
        #if UNITY_EDITOR
            EditorUtility.SetDirty(parent);
        #endif
    }
    
    public void RemoveChild(Node parent, Node child)
    {
        #if UNITY_EDITOR
            Undo.RecordObject(parent, "Behaviour Tree – Removed child");
        #endif
        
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
        #if UNITY_EDITOR
                EditorUtility.SetDirty(parent);
        #endif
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
