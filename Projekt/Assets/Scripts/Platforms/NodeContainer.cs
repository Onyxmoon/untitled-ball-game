using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[ExecuteAlways, RequireComponent(typeof(TileSize))]
public class NodeContainer : MonoBehaviour
{
    private TileSize MyTileSize;
    
    [SerializeField]private List<Node> nodeGroup;
    void Start()
    {
        MyTileSize = GetComponent<TileSize>();
        if(nodeGroup == null)
        {
        AssumeNodes();
        }
    }
    void Update()
    {
        
    }
    void AssumeNodes(){
        nodeGroup = new List<Node>();
        for(int i = 0; i < 4; i++)
        {
                nodeGroup.Add(new Node());
                nodeGroup[i].GroupID = i;
        }
        // North
        nodeGroup[0].Position.z = MyTileSize.max.z;
        nodeGroup[0].Direction = Direction.North;
        // East
        nodeGroup[1].Position.x = MyTileSize.max.x;
        nodeGroup[1].Direction = Direction.East;
        // West
        nodeGroup[2].Position.z = MyTileSize.min.z;
        nodeGroup[2].Direction = Direction.South;
        // South
        nodeGroup[3].Position.x = MyTileSize.min.x;
        nodeGroup[3].Direction = Direction.West;
    }
    
    public List<Node> GetAllEntries(){
        List<Node> EntryNodes = new List<Node>();
        foreach(Node node in nodeGroup)
        {
            if(node.IsEntry == true)
            {
                EntryNodes.Add(node);
            }
        }
        return EntryNodes;
    }

    public List<Node> GetAllEntries(Direction Direction){
        List<Node> EntryNodes = new List<Node>();
        foreach(Node node in nodeGroup)
        {
            if(node.IsEntry == true)
            {
                if(node.Direction == Direction)
                {
                    EntryNodes.Add(node);
                }
            }
        }
        return EntryNodes;
    }
    public List<Node> GetAllEntriesExceptID(int GroupID){
        List<Node> EntryNodesWithoutID = new List<Node>();
        foreach(Node node in nodeGroup)
        {
            if(node.GroupID != GroupID)
            {
                if(node.IsEntry == true) 
                {
                    EntryNodesWithoutID.Add(node);
                }
            }
        }
        return EntryNodesWithoutID;
    }
   
    public List<Node> GetAllEntriesExceptID(int GroupID, Direction Direction){
        List<Node> EntryNodesWithoutID = new List<Node>();
        foreach(Node node in nodeGroup)
        {
            if(node.GroupID != GroupID)
            {
                if(node.IsEntry == true) 
                {
                    if(node.Direction == Direction)
                    {
                        EntryNodesWithoutID.Add(node);
                    }
                }
            }
        }
        return EntryNodesWithoutID;
    }
    public List<Node> GetAllExists(){
        List<Node> ExitNodes = new List<Node>();
        foreach(Node node in nodeGroup)
        {
            if(node.IsExit == true)
            {
                ExitNodes.Add(node);
            }
        }
        return ExitNodes;
    }
    
    public List<Node> GetAllExists(Direction Direction){
        List<Node> ExitNodes = new List<Node>();
        foreach(Node node in nodeGroup)
        {
            if(node.IsExit == true)
            {
                if(node.Direction == Direction)
                {
                    ExitNodes.Add(node);
                }
            }
        }
        return ExitNodes;
    }
    public List<Node> GetAllExitsExceptID(int GroupID){
        List<Node> ExitNodesWithoutID = new List<Node>();
        foreach(Node node in nodeGroup)
        {
            if(node.GroupID != GroupID)
            {
                if(node.IsExit == true) 
                {
                    ExitNodesWithoutID.Add(node);
                }
            }
        }
        return ExitNodesWithoutID;
    }
   
    public List<Node> GetAllExitsExceptID(int GroupID, Direction Direction){
        List<Node> ExitNodesWithoutID = new List<Node>();
        foreach(Node node in nodeGroup)
        {
            if(node.GroupID != GroupID)
            {
                if(node.IsExit == true) 
                {
                    if(node.Direction == Direction)
                    {
                        ExitNodesWithoutID.Add(node);
                    }
                }
            }
        }
        return ExitNodesWithoutID;
    }
    public void SetNodes(List<Node> NewNodes)
    {
        nodeGroup = NewNodes;
    }
    public void SetNodes(List<Node> EntrieNodes, List<Node> ExitsNodes)
    {
        List<Node> AllNodes = new List<Node>();
        AllNodes.InsertRange(AllNodes.Count, EntrieNodes);
        AllNodes.InsertRange(AllNodes.Count, ExitsNodes);
        this.SetNodes(AllNodes);
    }
}
[Serializable]
public class Node
{
    public Vector3 Position = Vector3.zero;
    public int GroupID = 0;
    public bool IsExit = true;
    public bool IsEntry = true;
    public Direction Direction = Direction.North;
    public static Direction getOppositeDirection(Direction NormalDirection)
    {
        Direction OppositeDirection = Direction.North;
        switch (NormalDirection){
            case Direction.North:
                OppositeDirection = Direction.South;
                break;
            case Direction.East:
                OppositeDirection = Direction.West;
                break;
            case Direction.South:
                OppositeDirection = Direction.North;
                break;
            case Direction.West:
                OppositeDirection = Direction.East;
                break;
        }
        return OppositeDirection;
    }
}
public enum Direction
{
    North = 0,
    East = 1,
    South = 2,
    West = 3
}
