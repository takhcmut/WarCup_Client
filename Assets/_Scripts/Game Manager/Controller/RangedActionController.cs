using UnityEngine;

public class RangedActionController : EntityActionController
{
    [SerializeField] protected RangedChampionInfo rangedChampionInfo;
    [SerializeField] protected Transform projectileSpawnPoint;

    protected override void NormalAttack(GameObject target, float animationSpeed)
    {
        base.NormalAttack(target, animationSpeed);
        ProjectileSpawner.Instance.SpawnProjectile(
            rangedChampionInfo.SkillTriggerPoint / animationSpeed,
            projectileSpawnPoint.position,
            projectileSpawnPoint.rotation,
            rangedChampionInfo.NormalAttackInfo,
            target);
    }
    
    protected override void CastSkill(SocketCastSkillResponse response)
    {
        base.CastSkill(response);
        ProjectileSpawner.Instance.SpawnProjectile(
            rangedChampionInfo.SkillTriggerPoint,
            projectileSpawnPoint.position,
            projectileSpawnPoint.rotation,
            rangedChampionInfo.SkillInfo,
            new Vector3(response.XMousePos, 0, response.ZMousePos));
    }
}
