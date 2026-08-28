using UnityEngine;

public class AxeActionController : MeleeActionController
{
    protected override void Awake()
    {
        base.Awake();
        IsInterrupt = false;
    }
    
    protected override void CastSkill(SocketCastSkillResponse response)
    {
        AnimationController.SpecialAttack(response.SkillLength);
    }
}