using UnityEngine;

[CreateAssetMenu(fileName = "Arrow", menuName = "Scriptable Objects/Arrow")]
public class Arrow : ProjectileInfo
{
    public override void Move(Transform transform, GameObject Target, Vector3 TargetDir)
    {
        Vector3 direction;
        if (Target != null)
        {
            direction = (Target.transform.position  + Vector3.up - transform.position).normalized;
        }
        else
        {
            direction = TargetDir;
        }
        Debug.Log(direction);
        transform.position += direction * Speed * Time.deltaTime;
    }
}
