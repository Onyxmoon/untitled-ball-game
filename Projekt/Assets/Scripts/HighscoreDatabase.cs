using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "HighscoreDatabase", menuName = "ScriptableObjects/HighscoreDatabase", order = 1)]
public class HighscoreDatabase : ScriptableObject
{
    [SerializeField] private List<HighscoreData> highscoreDatas;

    public HighscoreData GetHighscoreData(int index)
    {
        return highscoreDatas[index];
    }

    public List<HighscoreData> GetHighscoreDatabase()
    {
        return highscoreDatas;
    }

    public void SaveHighscoreForLevel(int sceneBuildIndex, TimeSpan timeSpan)
    {
        var highscoreData = new HighscoreData
        {
            sceneBuildIndex = sceneBuildIndex,
            neededTime = timeSpan
        };
        highscoreDatas.Add(highscoreData);
    }
}

[Serializable]
public struct HighscoreData
{
    public int sceneBuildIndex;

    public TimeSpan neededTime;
}
