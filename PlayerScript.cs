using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    [Header("Player Movement")]
    public float playerSpeed = 1.9f;
    public float playerSprint = 3.5f;

    [Header("Player Health Things")]
    private float playerHealth = 120f;
    public float presentHealth;

    [Header("Player Script Camera")]
    public Transform playerCamera;

    [Header("References")]
    public CharacterController cC;
    public Transform cameraTransform;

    [Header("Player Animator and Gravity")]
    public float gravity = -9.81f;
    public Animator animator;

    [Header("Rotation Settings")]
    public float turnCalmTime = 0.1f;
    private float turnCalmVelocity;
    public float jumpRange = 1f;

    Vector3 velocity;
    private Vector3 moveDirection = Vector3.zero;
    public Transform surfaceCheck;
    bool onSurface;
    public float surfaceDistance = 0.4f;
    public LayerMask surfaceMask;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        presentHealth = playerHealth;
    }

    private void Update()
    {
        onSurface = Physics.CheckSphere(surfaceCheck.position, surfaceDistance, surfaceMask);

        if (onSurface && velocity.y < 0)
            velocity.y = -2f;

        HandleMovement();
        HandleJump();

        velocity.y += gravity * Time.deltaTime;

        Vector3 finalMove = new Vector3(moveDirection.x, velocity.y, moveDirection.z);
        cC.Move(finalMove * Time.deltaTime);
    }

    void HandleMovement()
    {
        if (cC == null || cameraTransform == null) return;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 direction = new Vector3(h, 0f, v).normalized;

        bool isSprinting = Input.GetButton("Sprint") &&
                           (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) &&
                           onSurface;

        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z)
                                * Mathf.Rad2Deg + playerCamera.eulerAngles.y;
            float currentAngle = transform.eulerAngles.y + 90f;
            float angle = Mathf.SmoothDampAngle(currentAngle, targetAngle,
                                                ref turnCalmVelocity, turnCalmTime);
            transform.rotation = Quaternion.Euler(0f, angle - 90f, 0f);

            float speed = isSprinting ? playerSprint : playerSpeed;
            moveDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward * speed;

            animator.SetBool("Idle", false);
            animator.SetBool("Walk", !isSprinting);
            animator.SetBool("Running", isSprinting);
            animator.SetBool("RifleWalk", false);
            animator.SetBool("IdleAim", false);
        }
        else
        {
            moveDirection = Vector3.zero;

            animator.SetBool("Idle", true);
            animator.SetBool("Walk", false);
            animator.SetBool("Running", false);
        }
    }

    void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && onSurface)
        {
            animator.SetTrigger("Jump");
            velocity.y = Mathf.Sqrt(jumpRange * -2f * gravity);
        }
    }

    public void playerHitDamage(float takeDamage)
    {
        presentHealth -= takeDamage;

        if(presentHealth <= 0)
        {
            PlayerDie();
        }
    }

    private void PlayerDie()
    {
        Cursor.lockState = CursorLockMode.None;
        Object.Destroy(gameObject, 1.0f);
    }
}