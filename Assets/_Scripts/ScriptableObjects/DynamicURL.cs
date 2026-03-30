using UnityEngine;

[CreateAssetMenu(fileName = "New Dynamic URL", menuName = "Scriptable Objects/URL/Dynamic URL", order = 2)]
public class DynamicURL : ScriptableObject
{
    [SerializeField] private string prefixUrl;
    [SerializeField] private string suffixUrl;

    public string PrefixUrl => prefixUrl;
    public string SuffixUrl => suffixUrl;
}
