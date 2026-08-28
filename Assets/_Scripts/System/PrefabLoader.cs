using System;
using System.Collections.Generic;
using UnityEngine;

public class PrefabLoader : MonoBehaviour
{
    [SerializeField] private List<ChampionPrefab> championPrefabs;
    [SerializeField] private List<MinionPrefab> minionPrefabs;
    [SerializeField] private List<TowerPrefab> buildingPrefabs;
    [SerializeField] private List<BurgPrefab> burgPrefabs;
    [SerializeField] private List<GameObject> resourcePrefabs;

    public GameObject SpawnChampion(int slot, int championId)
    {
        ChampionPrefab championPrefab = championPrefabs.Find(c => c.Slot == slot && c.ChampionId == championId);
        return championPrefab.Prefab;
    }
    
    public GameObject SpawnMinion(int slot, int minionId)
    {
        MinionPrefab minionPrefab = minionPrefabs.Find(m => m.Slot == slot && m.MinionId == minionId);
        return minionPrefab.Prefab;
    }

    public GameObject SpawnTower(int slot)
    {
        TowerPrefab towerPrefab = buildingPrefabs.Find(m => m.Slot == slot);
        return towerPrefab.Prefab;
    }
    
    public GameObject SpawnBurg(int slot)
    {
        BurgPrefab burgPrefabPrefab = burgPrefabs.Find(m => m.Slot == slot);
        return burgPrefabPrefab.Prefab;
    }

    public GameObject SpawnResource(bool isSmallMine)
    {
        return resourcePrefabs[isSmallMine == true ? 0 : 1];
    }
}
