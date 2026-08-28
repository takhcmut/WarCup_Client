using UnityEngine;
[CreateAssetMenu(fileName = "ChampionInfo", menuName = "Scriptable Objects/ChampionInfos/RangedInfo")]
public class  RangedChampionInfo : ChampionInfo
{
    [SerializeField] private ProjectileInfo NormalAttack;
    [SerializeField] private ProjectileInfo Skill;
    public ProjectileInfo NormalAttackInfo => NormalAttack;
    public ProjectileInfo SkillInfo => Skill;   
}
    