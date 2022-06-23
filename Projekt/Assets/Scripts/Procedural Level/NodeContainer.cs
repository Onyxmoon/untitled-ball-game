using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Markus Huth
/// </summary>
[ExecuteAlways, RequireComponent(typeof(TileSize))]
public class NodeContainer : MonoBehaviour
{
    [SerializeField]private List<LevelNode> nodeGroup;
    private TileSize MyTileSize;
    void Start()
    {
        MyTileSize = GetComponent<TileSize>();
        if(nodeGroup == null)
        {
        AssumeNodes();
        }
    }
    void AssumeNodes(){
        nodeGroup = new List<LevelNode>();
        for(int i = 0; i < 4; i++)
        {
                nodeGroup.Add(new LevelNode());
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
    
    public List<LevelNode> GetAllEntries(){
        List<LevelNode> EntryNodes = new List<LevelNode>();
        foreach(LevelNode node in nodeGroup)
        {
            if(node.IsEntry == true)
            {
                EntryNodes.Add(node);
            }
        }
        return EntryNodes;
    }

    public List<LevelNode> GetAllEntries(Direction Direction){
        List<LevelNode> EntryNodes = new List<LevelNode>();
        foreach(LevelNode node in nodeGroup)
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
    public List<LevelNode> GetAllEntriesExceptID(int GroupID){
        List<LevelNode> EntryNodesWithoutID = new List<LevelNode>();
        foreach(LevelNode node in nodeGroup)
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
   
    public List<LevelNode> GetAllEntriesExceptID(int GroupID, Direction Direction){
        List<LevelNode> EntryNodesWithoutID = new List<LevelNode>();
        foreach(LevelNode node in nodeGroup)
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
    public List<LevelNode> GetAllExists(){
        List<LevelNode> ExitNodes = new List<LevelNode>();
        foreach(LevelNode node in nodeGroup)
        {
            if(node.IsExit == true)
            {
                ExitNodes.Add(node);
            }
        }
        return ExitNodes;
    }
    
    public List<LevelNode> GetAllExists(Direction Direction){
        List<LevelNode> ExitNodes = new List<LevelNode>();
        foreach(LevelNode node in nodeGroup)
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
    public List<LevelNode> GetAllExitsExceptID(int GroupID){
        List<LevelNode> ExitNodesWithoutID = new List<LevelNode>();
        foreach(LevelNode node in nodeGroup)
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
   
    public List<LevelNode> GetAllExitsExceptID(int GroupID, Direction Direction){
        List<LevelNode> ExitNodesWithoutID = new List<LevelNode>();
        foreach(LevelNode node in nodeGroup)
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
    public void SetNodes(List<LevelNode> NewNodes)
    {
        nodeGroup = NewNodes;
    }
    public void SetNodes(List<LevelNode> EntrieNodes, List<LevelNode> ExitsNodes)
    {
        List<LevelNode> AllNodes = new List<LevelNode>();
        AllNodes.InsertRange(AllNodes.Count, EntrieNodes);
        AllNodes.InsertRange(AllNodes.Count, ExitsNodes);
        this.SetNodes(AllNodes);
    }
}
