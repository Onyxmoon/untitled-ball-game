using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[ExecuteAlways, RequireComponent(typeof(TileSize))]
public class NodeContainer : MonoBehaviour
{
    private TileSize myTileSize;
    [Serializable]
    private class Node
    {
        public Vector3 Position = Vector3.zero;
        public bool isExitOnly = false;
    }
    [Serializable]
    private class DependentNodeGroup
    {
        public Node[] DependentNodeArray;
    }
    [SerializeField]private DependentNodeGroup[] IndependentNodeGroups;
    void Start()
    {
        myTileSize = GetComponent<TileSize>();
        if(IndependentNodeGroups == null)
        {
        AssumeNodes();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void AssumeNodes(){
        IndependentNodeGroups = new DependentNodeGroup[4];
        for(int i = 0; i < IndependentNodeGroups.Length; i++)
        {
            IndependentNodeGroups[i] = new DependentNodeGroup();
            IndependentNodeGroups[i].DependentNodeArray = new Node[1];
            for(int j = 0; j < IndependentNodeGroups[i].DependentNodeArray.Length; j++)
            {
                IndependentNodeGroups[i].DependentNodeArray[j] = new Node();
            }
        }
        // North
        IndependentNodeGroups[0].DependentNodeArray[0].Position.z = myTileSize.max.z;
        // East
        
        IndependentNodeGroups[1].DependentNodeArray[0].Position.x = myTileSize.max.x;
        // West
        
        IndependentNodeGroups[2].DependentNodeArray[0].Position.z = myTileSize.min.z;
        // South
        
        IndependentNodeGroups[3].DependentNodeArray[0].Position.x = myTileSize.min.x;
    }
}
