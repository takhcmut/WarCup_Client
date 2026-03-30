using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Scriptable Objects/PlayerData")]
public class PlayerData : ScriptableObject
{
    public int HP;
    public int DEF;
    public int ATK;
    public float speed;
    public float ATKSpeed;
    public float ATKRange;

    public GameObject modelPrefab; // load prefab from scriptable object
}
