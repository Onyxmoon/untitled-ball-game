using System;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
[CreateAssetMenu(fileName = "SceneDatabase", menuName = "ScriptableObjects/SceneDatabase", order = 1)]
public class SceneDatabase : ScriptableObject
{
    [SerializeField] private List<SceneData> sceneDatas;

    public SceneData GetSceneData(int index)
    {
        return sceneDatas[index];
    }

    public IEnumerable<SceneData> GetSceneDatas()
    {
        return sceneDatas;
    }

    public SceneData GetSceneDataFromBuildIndex(int buildIndex)
    {
        var foundSceneData = sceneDatas.Find(data => data.sceneBuildIndex == buildIndex);

        return foundSceneData;
    }

    public SceneData GetNextSceneData(int buildIndex)
    {
        return sceneDatas[(sceneDatas.IndexOf(GetSceneDataFromBuildIndex(buildIndex)) + 1) % sceneDatas.Count];
    }
}

[Serializable]
public struct SceneData
{
    public int sceneBuildIndex;

    public List<AudioClip> backgroundMusic;
    public List<AudioClip> battleMusic;
}