using UnityEngine;
[CreateAssetMenu(fileName = "ChampionInfo", menuName = "Scriptable Objects/ChampionInfos/KnightInfo")]
public class KnightChampionInfo : ChampionInfo
{
    [Range(0.1f, 100f)]
    public float ChargeDistance = 2.5f;
    [Range(0.1f, 100f)]
    public float ChargeSpeed = 5f;
}