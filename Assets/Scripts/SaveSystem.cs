using System.IO;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public int levelIndex;
    public string saveName;
    public string dateTime;
}

public static class SaveSystem
{
    private static string SavePath(int slot) => Application.persistentDataPath + $"/save_{slot}.json";

    public static void SaveGame(int slot, int levelIndex)
    {
        SaveData data = new SaveData
        {
            levelIndex = levelIndex,
            saveName = $"Slot {slot} - Level {levelIndex}",
            dateTime = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        };

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath(slot), json);
        Debug.Log($"💾 Saved to Slot {slot}: Level {levelIndex}");
    }

    public static SaveData LoadGame(int slot)
    {
        string path = SavePath(slot);
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<SaveData>(json);
        }
        return null;
    }

    public static bool HasSave(int slot)
    {
        return File.Exists(SavePath(slot));
    }
}