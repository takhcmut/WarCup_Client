using UnityEngine;

public class PlayerController : MonoBehaviour
{

    [SerializeField] float speed = 6f;
    [SerializeField] float rotationSpeed = 720f;
 

    Animator playerMovementAnimation;

    PlayerBase playerType;

    private void Start()
    {
        playerType = GetComponent<PlayerBase>();
        playerMovementAnimation = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        Vector3 moveDir = new Vector3(horizontalInput, 0, verticalInput);

        if (moveDir != Vector3.zero)
        {
            move(moveDir);
            RotatePlayer(moveDir);
        }
        else playerMovementAnimation.SetBool("isWalking", false);

        if (Input.GetKeyDown(KeyCode.E)) SpecialMove();


    }


    private void move(Vector3 moveDir)
    {
        transform.Translate(Vector3.forward * (speed * Time.deltaTime));
        playerMovementAnimation.SetBool("isWalking", true);
    }

    void RotatePlayer(Vector3 moveDir)
    {

        Quaternion targetRotation = Quaternion.LookRotation(moveDir);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    void SpecialMove()
    {
        playerType.SpecialMove();

    }

    
}
