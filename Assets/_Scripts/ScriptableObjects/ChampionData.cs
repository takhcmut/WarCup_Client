using UnityEngine;

[CreateAssetMenu(fileName = "New Champion Data", menuName = "Scriptable Objects/Champion Data", order = 2)]
public class ChampionData : ScriptableObject
{
    [SerializeField] private Sprite championSprite;
    [SerializeField] private string championName;
    
    public Sprite ChampionSprite => championSprite;
    public string ChampionName => championName;
}