using System.IO;
using UnityEngine;

public static class SaveGame
{
    public static void PersistObject<T>(T dataObject, string fileName)
    {
        
        File.WriteAllText($"{ Application.persistentDataPath}/{fileName}.json", 
            JsonUtility.ToJson(dataObject));
    }

    public static T LoadObject<T>(string fileName) where T : class, new()
    {
        if (File.Exists($"{ Application.persistentDataPath}/{fileName}.json"))
        {
            var newObject = new T();
            var fileContents = File.ReadAllText($"{ Application.persistentDataPath}/{fileName}.json");
            JsonUtility.FromJsonOverwrite(fileContents, newObject);
            return newObject;
        }

        throw new FileNotFoundException();
    }

    public static bool PersistedObjectExists(string fileName)
    {
        return File.Exists($"{Application.persistentDataPath}/{fileName}.json");
    }
}
