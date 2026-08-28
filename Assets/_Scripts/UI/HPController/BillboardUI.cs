using UnityEngine;

public class BillboardUI : MonoBehaviour
{
    [SerializeField] private Camera cam;

    private void Start()
    {
        if (cam == null)
            cam = Camera.main;
    }

    private void LateUpdate()
    {
        if (!cam) return;
        transform.rotation = cam.transform.rotation;
    }
}
