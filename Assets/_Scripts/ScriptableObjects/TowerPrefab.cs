using UnityEngine;

[CreateAssetMenu(fileName = "New Tower Prefab", menuName = "Scriptable Objects/Tower Prefab", order = 5)]
public class TowerPrefab : ScriptableObject
{
    [SerializeField] private short slot;
    [SerializeField] private GameObject towerPrefab;
    
    public short Slot => slot;
    public GameObject Prefab => towerPrefab;
}