using UnityEngine;
using System.IO;

public static class SaveSystem 
{
    private const string fileName = "oo_savedgame.json";
    // getting the path of where i saved it
    private static string getPath()
    {
        return Path.Combine(Application.persistentDataPath, fileName);
    }

    // it should be something like {"suspitionValue":0.4f,"rebellionValue":0.5f}
    public static void saveGame(GameState state) {
        string json = JsonUtility.ToJson(state, true);
        File.WriteAllText(getPath(), json); // write the text
    }

    public static GameState loadGame()
    {
        if (!existsGame()) return null; // it doesnt have a game saved
        // get json
        try
        {
            string json = File.ReadAllText(getPath());
            return JsonUtility.FromJson<GameState>(json);
        }
        catch (System.Exception e)
        {
            Debug.LogError("[ERROR] Coudnt load game:  " + e.Message);
            return null;                     
        }
    }

    //if it has already a game
    public static bool existsGame()
    {
        return File.Exists(getPath());
    }

    public static void deleteSave()
    {
        string path = getPath();
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
