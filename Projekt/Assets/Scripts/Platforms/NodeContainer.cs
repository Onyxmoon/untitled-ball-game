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
        //nodeGroup = new Node[4];
        for(int i = 0; i < 4; i++)
        {
                nodeGroup[i] = new Node();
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
