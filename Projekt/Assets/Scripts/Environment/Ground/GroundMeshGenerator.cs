using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
[ExecuteAlways]
public class GroundMeshGenerator : MonoBehaviour
{
    private Terrain _terrain;
    
    public int width = 256;
    public int height = 256;
    public int depth = 25;
    public float scale = 20f;
    
    public bool animate = false;
    public float speed = 5;
    
    [Min(1)]
    public float offsetX = 100;
    [Min(1)]
    public float offsetY = 100;

    private void Start()
    {
        _terrain = GetComponent<Terrain>();
    }

    private void Update()
    {
        _terrain.terrainData = GenerationTerrainData(_terrain.terrainData);
        
        if(animate)
        {
            offsetX += Time.deltaTime * speed;
        }
    }

    private TerrainData GenerationTerrainData(TerrainData currentTerrainData)
    {
        currentTerrainData.heightmapResolution = width + 1;
        currentTerrainData.baseMapResolution = width + 1;
        
        currentTerrainData.size = new Vector3(width, depth, height);
        currentTerrainData.SetHeights(0 ,0, GenerateTerrainHeights());

        return currentTerrainData;
    }

    private float[,] GenerateTerrainHeights()
    {
        var heights = new float[this.width, this.height];

        for (var x = 0; x < width; x++)
        {
            for (var y = 0; y < height; y++)
            {
                heights[x, y] = CalculateHeight(x, y);
            }
        }

        return heights;
    }

    [SuppressMessage("ReSharper", "PossibleLossOfFraction")]
    private float CalculateHeight(int x, int y)
    {
        var xCoordinate = ((float)x / width * scale) + offsetX;
        var yCoordinate = ((float)y / height * scale) + offsetY;

        return Mathf.PerlinNoise(xCoordinate, yCoordinate);
    }
}
