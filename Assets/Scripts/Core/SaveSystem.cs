using System;
using System.IO;
using UnityEngine;

[Serializable]
public class SaveData
{
    public double cycles;
    public double totalHistoricalCycles;
    public int    researchTokens;
    public int[]  producerOwned;
    public int    tapLevel;
    public float  alignment;
    public float  capacity;
}

public static class SaveSystem
{
    static string SavePath => Path.Combine(Application.persistentDataPath, "neuralsave.json");

    public static void Save(NeuralIncGame game)
    {
        var d = new SaveData
        {
            cycles                = game.Cycles,
            totalHistoricalCycles = game.TotalHistoricalCycles,
            researchTokens        = game.ResearchTokens,
            producerOwned         = (int[])game.ProducerOwned.Clone(),
            tapLevel              = game.TapLevel,
            alignment             = game.Alignment,
            capacity              = game.Capacity,
        };
        try   { File.WriteAllText(SavePath, JsonUtility.ToJson(d, true)); }
        catch (Exception e) { Debug.LogError($"[SaveSystem] Save failed: {e.Message}"); }
    }

    public static SaveData Load()
    {
        if (!File.Exists(SavePath)) return null;
        try   { return JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath)); }
        catch { return null; }
    }

    public static void DeleteSave()
    {
        if (File.Exists(SavePath)) File.Delete(SavePath);
    }
}
