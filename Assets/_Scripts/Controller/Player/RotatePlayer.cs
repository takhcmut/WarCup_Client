using UnityEngine;

public class RotatePlayer : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] Camera PlayerCamera;

private void Update()
    {
        rotate();
       
    }
    void rotate()
    {

        Ray ray = PlayerCamera.ScreenPointToRay(Input.mousePosition); // make a ray from camera to to mouse postion

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector3 lookAtPoint = hit.point;
            lookAtPoint.y = transform.position.y; 


            Vector3 direction = lookAtPoint - transform.position;

            if (direction.sqrMagnitude > 0.6f) // khoang cach chuot toi vi tri nhan vat nho qua thi ko xoay , tranh xoay lien tuc
            {
                transform.LookAt(lookAtPoint); // rotate function
            }

        }
    }

}
