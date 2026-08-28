using UnityEngine;

[CreateAssetMenu(fileName = "New Champion Prefab", menuName = "Scriptable Objects/Champion Prefab", order = 3)]
public class ChampionPrefab : ScriptableObject
{
    [SerializeField] private short slot;
    [SerializeField] private short championId;
    [SerializeField] private GameObject championPrefab;
    
    public short Slot => slot;
    public short ChampionId => championId;
    public GameObject Prefab => championPrefab;
}
