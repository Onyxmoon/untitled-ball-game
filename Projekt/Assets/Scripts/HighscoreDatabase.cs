using System;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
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

    public void SaveHighscoreForLevel(int sceneBuildIndex, float timeSpan, float progress, int collectedBits)
    {
        var candidateHighscoreData = new HighscoreData
        {
            sceneBuildIndex = sceneBuildIndex,
            neededTime = timeSpan,
            levelProgress = progress,
            collectedBits = collectedBits
        };
        
        // Check against last highscore
        if (highscoreDatas.Exists(data => data.sceneBuildIndex == sceneBuildIndex))
        {
            var lastHighscoreData = highscoreDatas.Find(data => data.sceneBuildIndex == sceneBuildIndex);

            if (candidateHighscoreData.levelProgress >= lastHighscoreData.levelProgress)
            {
                highscoreDatas.Remove(lastHighscoreData);
                highscoreDatas.Add(candidateHighscoreData);
            } else if ((Mathf.Abs((candidateHighscoreData.neededTime - lastHighscoreData.neededTime) 
                                  / lastHighscoreData.neededTime)) > 0.5)
            {
                highscoreDatas.Remove(lastHighscoreData);
                highscoreDatas.Add(candidateHighscoreData);
            }
        }
        else
        {
            highscoreDatas.Add(candidateHighscoreData);
        }
    }
}

[Serializable]
public struct HighscoreData
{
    public int sceneBuildIndex;
    
    public float neededTime;

    public float levelProgress;

    public int collectedBits;
}
