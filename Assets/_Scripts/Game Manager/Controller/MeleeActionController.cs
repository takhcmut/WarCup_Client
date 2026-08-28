using UnityEngine;

public class MeleeActionController : EntityActionController
{
    [SerializeField] private ChampionInfo meleeChampionInfo;
    protected ChampionInfo MeleeChampionInfo => meleeChampionInfo;
    
    protected override void CastSkill(SocketCastSkillResponse response)
    {
        base.CastSkill(response);
        AnimationController.SpecialAttack(meleeChampionInfo.SkillAnimationDuration);
    }
}