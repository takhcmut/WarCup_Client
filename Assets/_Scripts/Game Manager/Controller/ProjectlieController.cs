using UnityEngine;
public class ProjectileController : MonoBehaviour
{
    [SerializeField] private ProjectileInfo _info;
    private float _lifeTime = 0;
    private GameObject _target;
    private Vector3 _targetDirection;
    private void Update()
    {
        _info.Move(transform, _target, _targetDirection);
        _lifeTime += Time.deltaTime;
        if (_lifeTime * _info.Speed >= _info.Range || ( _target == null && _targetDirection == null))
        {
            Destroy(gameObject);
        }
    }

    public void Intialize(GameObject value)
    {
        _target = value;
    }
    public void Intialize(Vector3 value)
    {
        _targetDirection = (value - transform.position).normalized;
        _targetDirection.y = 0;
    }
    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject == _target && _info.CheckDestroyCondition() )
        {
            Instantiate(_info.ImpactEffectPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject, 0.1f);
        }
    }
}
