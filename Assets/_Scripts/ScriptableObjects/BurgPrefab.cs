using UnityEngine;

[CreateAssetMenu(fileName = "New Burg Prefab", menuName = "Scriptable Objects/Burg Prefab", order = 6)]
public class BurgPrefab : ScriptableObject
{
    [SerializeField] private short slot;
    [SerializeField] private GameObject burgPrefab;
    
    public short Slot => slot;
    public GameObject Prefab => burgPrefab;
}