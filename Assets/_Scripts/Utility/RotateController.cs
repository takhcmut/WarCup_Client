using UnityEngine;

public class RotateController : MonoBehaviour
{
    private readonly Vector3 _rotationSpeed = new Vector3(0, 0, 360);
    public bool IsRotate { get; set; }
    
    void Update()
    {
        if (IsRotate)
        {
            transform.Rotate(_rotationSpeed * Time.deltaTime); 
        }
    }
}
