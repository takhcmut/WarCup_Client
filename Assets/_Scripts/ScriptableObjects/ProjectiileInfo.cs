using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileInfo", menuName = "Scriptable Objects/ProjectileInfo")]
public class ProjectileInfo : ScriptableObject
{
    [SerializeField] private float _Speed;
    [SerializeField] private float _Range;
    [SerializeField] private ProjectileController _ProjectilePrefab;
    [SerializeField] private GameObject _ImpactEffectPrefab;
    public float Speed => _Speed;
    public float Range => _Range;
    public ProjectileController ProjectilePrefab => _ProjectilePrefab;
    public GameObject ImpactEffectPrefab => _ImpactEffectPrefab;
    public virtual void Move(Transform transform, GameObject Target = null, Vector3 TargetDir = default) { }
    public virtual bool CheckDestroyCondition() { return true; }
}