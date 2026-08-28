using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

public class CameraSwitch : MonoBehaviour
{
    [SerializeField] CinemachineCamera playerFollowCamera;
    
    private bool isLocked = true;

    [SerializeField] float panSpeed = 35f;
    [SerializeField] float edgeThreshold = 20f;


    public LayerMask groundLayer; // Layer mặt phẳng map

    Transform playerPosition;

    void OnEnable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnLoadModelFinish += SetCinemachineCamera;
        }
    }
    
    void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnLoadModelFinish -= SetCinemachineCamera;
        }
    }

    private void SetCinemachineCamera()
    {
        playerPosition = FindAnyObjectByType<PlayerController>().transform;
        playerFollowCamera.LookAt = playerPosition;
        playerFollowCamera.Follow = playerPosition;
    }
    
    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Space) && !isLocked)
        {
            GetComponent<Camera>().fieldOfView = 45f;
            playerFollowCamera.gameObject.SetActive(true);
            
            isLocked = true;
        }

        else if (Input.GetKeyDown(KeyCode.Space) && isLocked)
        {

            playerFollowCamera.gameObject.SetActive(false);

            GetComponent<Camera>().fieldOfView = 72f;
            isLocked = false;
        }

        PanCameraWithRay();
    }


    void PanCameraWithRay()
    {
  
        Vector2 mousePos = Input.mousePosition;
        Vector3 moveDirection = Vector3.zero;

        if (mousePos.x <= edgeThreshold)
            moveDirection += GetRaycastDirection(Vector2.left);
        else if (mousePos.x >= Screen.width - edgeThreshold)
            moveDirection += GetRaycastDirection(Vector2.right);

        if (mousePos.y <= edgeThreshold)
            moveDirection += GetRaycastDirection(Vector2.down);
        else if (mousePos.y >= Screen.height - edgeThreshold)
            moveDirection += GetRaycastDirection(Vector2.up);

        transform.position += moveDirection.normalized * panSpeed * Time.deltaTime;

    }


    
    Vector3 GetRaycastDirection(Vector2 screenEdgeDir)
    {
        Vector2 testPos = (Vector2)Input.mousePosition + screenEdgeDir * 50f;

        Ray ray = Camera.main.ScreenPointToRay(testPos);
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, groundLayer))
        {
            Vector3 camPos = transform.position;
            Vector3 target = hit.point;

            Vector3 flatDir = target - camPos;
            flatDir.y = 0f; // Giữ hướng ngang

            return flatDir.normalized;
        }

        return Vector3.zero;
    }
}
