using System;
using System.IO;

using UnityEngine;

public class rlacjfghks95_DataManager
{
    private const string DefaultSaveFileName = "savefile.json";
    private const string GameSaveFileName = "game_save.json";
    private const string GameSaveSeedPath = "Datas/SAMEnemySaveData";

    public void Init()
    {
    }

    public void Save<T>(T data, string fileName = DefaultSaveFileName)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(GetSavePath(fileName), json);
    }

    public T Load<T>(string fileName = DefaultSaveFileName) where T : new()
    {
        string path = GetSavePath(fileName);
        if (!File.Exists(path))
        {
            T newData = new();
            Save(newData, fileName);
            return newData;
        }

        string json = File.ReadAllText(path);
        return JsonUtility.FromJson<T>(json);
    }

    public void SaveGame(rlacjfghks95_GameSaveData data)
    {
        Save(data, GameSaveFileName);
    }

    public rlacjfghks95_GameSaveData LoadGame()
    {
        string path = GetSavePath(GameSaveFileName);
        if (!File.Exists(path))
            ResetGame();

        rlacjfghks95_GameSaveData data = Load<rlacjfghks95_GameSaveData>(GameSaveFileName);
        rlacjfghks95_GameSaveData seed = LoadGameSeed();
        bool changed = false;

        foreach (rlacjfghks95_EnemySaveData seedEnemy in seed.enemies)
        {
            if (ContainsEnemy(data, seedEnemy.id))
                continue;

            data.enemies.Add(CopyEnemy(seedEnemy));
            changed = true;
        }

        if (changed)
            SaveGame(data);

        return data;
    }

    public rlacjfghks95_GameSaveData ResetGame()
    {
        rlacjfghks95_GameSaveData data = LoadGameSeed();
        SaveGame(data);
        return LoadGame();
    }

    private rlacjfghks95_GameSaveData LoadGameSeed()
    {
        TextAsset seed = Resources.Load<TextAsset>(GameSaveSeedPath);
        if (seed == null)
            throw new InvalidOperationException($"Missing game save seed at Resources/{GameSaveSeedPath}.json");

        return JsonUtility.FromJson<rlacjfghks95_GameSaveData>(seed.text);
    }

    private static bool ContainsEnemy(rlacjfghks95_GameSaveData data, string id)
    {
        foreach (rlacjfghks95_EnemySaveData enemy in data.enemies)
        {
            if (enemy.id == id)
                return true;
        }

        return false;
    }

    private static rlacjfghks95_EnemySaveData CopyEnemy(rlacjfghks95_EnemySaveData enemy)
    {
        return new rlacjfghks95_EnemySaveData
        {
            id = enemy.id,
            prefab = enemy.prefab,
            position = enemy.position,
            removed = enemy.removed
        };
    }

    private string GetSavePath(string fileName)
    {
        return Path.Combine(Application.persistentDataPath, fileName);
    }
}
