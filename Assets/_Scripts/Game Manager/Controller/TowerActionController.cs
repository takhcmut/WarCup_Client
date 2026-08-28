using UnityEngine;
using System.Collections;

public class TowerActionController : RangedActionController
{
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private float maxLineIdleTime = 1.5f;

    private GameObject currentTarget;
    private Coroutine followTargetCoroutine;
    private float lastAttackTime;

    protected override void Awake()
    {
        base.Awake();
        if (lineRenderer != null)
            lineRenderer.enabled = false;
    }
    protected override void NormalAttack(GameObject target, float animationSpeed)
    {
        if (lineRenderer == null || target == null) return;

        ProjectileSpawner.Instance.SpawnProjectile(
            rangedChampionInfo.SkillTriggerPoint / animationSpeed,
            projectileSpawnPoint.position,
            projectileSpawnPoint.rotation,
            rangedChampionInfo.NormalAttackInfo,
            target);

        currentTarget = target;
        lastAttackTime = Time.time;
        lineRenderer.enabled = true;
        lineRenderer.SetPosition(0, projectileSpawnPoint.position + Vector3.up);

        if (followTargetCoroutine != null)
            StopCoroutine(followTargetCoroutine);

        followTargetCoroutine = StartCoroutine(FollowTargetUntilNull());
    }

    private IEnumerator FollowTargetUntilNull()
    {
        while (currentTarget != null)
        {
            if (Time.time - lastAttackTime > maxLineIdleTime)
                break;

            if (projectileSpawnPoint != null)
                lineRenderer.SetPosition(0, projectileSpawnPoint.position + Vector3.up);

            if (currentTarget != null)
                lineRenderer.SetPosition(1, currentTarget.transform.position + Vector3.up);

            yield return null;
        }

        lineRenderer.enabled = false;
        currentTarget = null;
    }
}
