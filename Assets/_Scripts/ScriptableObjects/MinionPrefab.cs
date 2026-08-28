using UnityEngine;

[CreateAssetMenu(fileName = "New Minion Prefab", menuName = "Scriptable Objects/Minion Prefab", order = 4)]
public class MinionPrefab : ScriptableObject
{
    [SerializeField] private short slot;
    [SerializeField] private short mininonId;
    [SerializeField] private GameObject championPrefab;
    
    public short Slot => slot;
    public short MinionId => mininonId;
    public GameObject Prefab => championPrefab;
}