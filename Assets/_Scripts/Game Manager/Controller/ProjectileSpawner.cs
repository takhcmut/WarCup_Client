using System.Collections;
using UnityEngine;

public class ProjectileSpawner : MonoBehaviour
{    public static ProjectileSpawner Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null) { Instance = this; } else { Instance = this; }
    }
    private void OnEnable()
    {
        //Event registering
    }
    public void SpawnProjectile(float delay, Vector3 position, Quaternion rotation, ProjectileInfo info, GameObject target = null)
    {
        StartCoroutine(SpawnProjectileCoroutine(delay, position, rotation, info, target));
    }
    public void SpawnProjectile(float delay, Vector3 position, Quaternion rotation, ProjectileInfo info, Vector3 target)
    {
        StartCoroutine(SpawnProjectileCoroutine(delay, position, rotation, info, target));
    }
    private IEnumerator SpawnProjectileCoroutine(float delay, Vector3 position, Quaternion rotation, ProjectileInfo info, GameObject target = null)
    {
        yield return new WaitForSeconds(delay);
        ProjectileController projectile = Instantiate(info.ProjectilePrefab, position + Vector3.up, rotation);
        if (target != null)
        {
            projectile.Intialize(target);
        }
    } 
    private IEnumerator SpawnProjectileCoroutine(float delay, Vector3 position, Quaternion rotation, ProjectileInfo info, Vector3 target)
    {
        yield return new WaitForSeconds(delay);
        ProjectileController projectile = Instantiate(info.ProjectilePrefab, position + Vector3.up, rotation);
        projectile.Intialize(target);
    }
}
