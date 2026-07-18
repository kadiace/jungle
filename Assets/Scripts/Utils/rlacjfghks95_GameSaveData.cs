using System.Collections.Generic;

using UnityEngine;

[System.Serializable]
public class rlacjfghks95_GameSaveData
{
    public Vector3 playerPosition = new(0f, 1f, 110f);
    public int playerHp = 6;
    public List<rlacjfghks95_EnemySaveData> enemies = new();
}

[System.Serializable]
public class rlacjfghks95_EnemySaveData
{
    public string id;
    public string prefab;
    public Vector3 position;
    public bool removed;
}
