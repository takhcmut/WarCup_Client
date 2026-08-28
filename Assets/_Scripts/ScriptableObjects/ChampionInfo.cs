using UnityEngine;

[CreateAssetMenu(fileName = "ChampionInfo", menuName = "Scriptable Objects/ChampionInfos/ChampionInfo")]
public class ChampionInfo : ScriptableObject
{
    [Range(0.1f, 1f)]
    public float SkillTriggerPoint = 0.5f;
    [Range(0.1f, 1f)]
    public float NormalAttackTriggerPoint = 0.5f;
    [Range(0f, 10f)]
    public float SkillAnimationDuration = 0.5f;
}
