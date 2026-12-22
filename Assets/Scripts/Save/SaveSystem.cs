using System;
using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");
    private static string BrokenSavePath => Path.Combine(Application.persistentDataPath, "save.broken.json");
    public static void Save(SaveData data)
    {
        File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
    }

    public static SaveData Load()
    {
        if (!File.Exists(SavePath))
        {
            return new SaveData();
        }

        string json = File.ReadAllText(SavePath);
        SaveData data = null;
        try
        {
            data = JsonUtility.FromJson<SaveData>(json);
        }
        catch (ArgumentException)
        {
        }

        if (data == null)
        {
            File.Copy(SavePath, BrokenSavePath, true);
            File.Delete(SavePath);
            Debug.LogWarning("Save file was broken, starting a fresh one. Old file kept at " + BrokenSavePath);
            return new SaveData();
        }
        return data;
    }
}
