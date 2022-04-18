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

    // Update is called once per frame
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
        nodeGroup[0].IsNorth = true;
        // East
        nodeGroup[1].Position.x = MyTileSize.max.x;
        nodeGroup[1].IsEast = true;
        // West
        nodeGroup[2].Position.z = MyTileSize.min.z;
        nodeGroup[2].IsWest = true;
        // South
        nodeGroup[3].Position.x = MyTileSize.min.x;
        nodeGroup[3].IsSouth = true;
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
    public List<Node> GetAllExitsExceptID(int GroupID){
        List<Node> ExitNodesWithoutID = new List<Node>();
        foreach(Node node in nodeGroup)
        {
            if(node.GroupID != GroupID)
            {
                if(node.IsEntry == true) 
                {
                    ExitNodesWithoutID.Add(node);
                }
            }
        }
        return ExitNodesWithoutID;
    }
    public void SetNodes(List<Node> NewNodes)
    {
        nodeGroup = NewNodes;
    }
}
[Serializable]
    public class Node
    {
        public Vector3 Position = Vector3.zero;
        public int GroupID = 0;
        public bool IsExit = true;
        public bool IsEntry = true;
        public bool IsNorth = false;
        public bool IsEast = false;
        public bool IsSouth = false;
        public bool IsWest = false;
    }
