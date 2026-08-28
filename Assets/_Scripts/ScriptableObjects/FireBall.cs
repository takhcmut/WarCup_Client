using UnityEngine;

[CreateAssetMenu(fileName = "FireBall", menuName = "Scriptable Objects/FireBall")]
public class FireBall : ProjectileInfo
{
    public override bool CheckDestroyCondition()
    {
        return false;
    }
}
