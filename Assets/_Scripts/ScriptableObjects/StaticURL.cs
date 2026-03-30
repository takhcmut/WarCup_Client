using UnityEngine;

[CreateAssetMenu(fileName = "New Static URL", menuName = "Scriptable Objects/URL/Static URL", order = 1)]
public class StaticURL : ScriptableObject
{
    [SerializeField] private string url;

    public string URL => url;
}
