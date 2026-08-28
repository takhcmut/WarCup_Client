using UnityEngine;

public class BuildingController : MonoBehaviour
{
    string ID;

    void Start()
    {
        ID = GetComponent<IDController>().ID;
    }
}
