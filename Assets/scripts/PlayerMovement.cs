using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody rb;
    public Transform cameraTransform;

    public float walkSpeed = 4f;
    public float runSpeed = 7f;
    public float mouseSensitivity = 2f;

    public float jumpForce = 6f;
    public bool canMove = true;

    public bool autoJumpOnObstacle = true;
    public float obstacleCheckDistance = 0.8f;
    public float autoJumpCooldown = 0.4f;

    private float xRotation = 0f;
    private float moveX;
    private float moveZ;
    private float lastAutoJumpTime;

    void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (cameraTransform == null)
            cameraTransform = GetComponentInChildren<Camera>().transform;

        rb.freezeRotation = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        LookAround();

        if (!canMove)
        {
            moveX = 0;
            moveZ = 0;
            return;
        }

        moveX = Input.GetAxis("Horizontal");
        moveZ = Input.GetAxis("Vertical");

        // نط يدوي
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            Jump();
        }

        // نط تلقائي عند الدرج أو العائق الصغير
        if (autoJumpOnObstacle)
        {
            AutoJumpIfObstacle();
        }
    }

    void FixedUpdate()
    {
        if (!canMove)
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
            return;
        }

        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        Vector3 moveDirection = transform.right * moveX + transform.forward * moveZ;
        moveDirection = moveDirection.normalized;

        Vector3 velocity = moveDirection * speed;
        velocity.y = rb.linearVelocity.y;

        rb.linearVelocity = velocity;
    }

    void Jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    bool IsGrounded()
    {
        // Ray من جسم اللاعب لتحت
        return Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, 1.3f);
    }

    void AutoJumpIfObstacle()
    {
        if (!IsGrounded())
            return;

        if (Time.time < lastAutoJumpTime + autoJumpCooldown)
            return;

        Vector3 moveDirection = transform.right * moveX + transform.forward * moveZ;

        if (moveDirection.magnitude < 0.1f)
            return;

        moveDirection.Normalize();

        Vector3 rayStart = transform.position + Vector3.up * 0.35f;

        if (Physics.Raycast(rayStart, moveDirection, obstacleCheckDistance))
        {
            lastAutoJumpTime = Time.time;
            Jump();
        }
    }

    void LookAround()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
}