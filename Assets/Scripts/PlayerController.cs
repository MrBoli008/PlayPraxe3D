using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private bool faceMoveDirection;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 5f;

    [Header("Sprint")]
    [SerializeField] private float sprintMultiplier = 1.6f;
    [SerializeField] private float maxStamina = 5f;
    [SerializeField] private float staminaRegen = 1f;
    [SerializeField] private float minStaminaToSprint = 1f;

    [Header("Ground")]
    [SerializeField] private float maxGroundAngle = 50f;

    public float Stamina { get; private set; }
    public float MaxStamina => maxStamina;
    public bool IsGrounded => isGrounded;
    public bool IsSprinting { get; private set; }
    public bool ControlEnabled => controlEnabled && Time.time >= controlLockedUntil;

    private Animator animator;
    private Rigidbody rb;
    private InputAction sprintAction;
    private Vector2 moveInput;
    private bool isGrounded;
    private bool groundContact;
    private bool exhausted;
    private bool controlEnabled = true;
    private float controlLockedUntil;
    private float minGroundNormalY;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.sleepThreshold = 0f;
        animator = GetComponentInChildren<Animator>();
        Stamina = maxStamina;
        minGroundNormalY = Mathf.Cos(maxGroundAngle * Mathf.Deg2Rad);

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        PlayerInput playerInput = GetComponent<PlayerInput>();
        if (playerInput != null && playerInput.actions != null)
            sprintAction = playerInput.actions.FindAction("Sprint");

        if (GetComponent<PlayerHealth>() == null)
            gameObject.AddComponent<PlayerHealth>();
    }

    void Update()
    {
        UpdateStamina();
        UpdateAnimator();
    }

    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded && ControlEnabled)
        {
            isGrounded = false;
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            AnimatorSafe.Trigger(animator, "Jump");
        }
    }

    public void SetControlEnabled(bool enabled)
    {
        controlEnabled = enabled;
    }

    public void LockControl(float seconds)
    {
        controlLockedUntil = Mathf.Max(controlLockedUntil, Time.time + seconds);
    }

    public void ApplyKnockback(Vector3 impulse, float lockSeconds)
    {
        LockControl(lockSeconds);
        rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
        rb.AddForce(impulse, ForceMode.Impulse);
    }

    void FixedUpdate()
    {
        isGrounded = groundContact;
        groundContact = false;

        if (Time.time < controlLockedUntil) return;

        if (!controlEnabled)
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            return;
        }

        Vector3 movement = GetMoveDirection();
        float speed = moveSpeed * (IsSprinting ? sprintMultiplier : 1f);

        Vector3 velocity = rb.linearVelocity;
        velocity.x = movement.x * speed;
        velocity.z = movement.z * speed;
        rb.linearVelocity = velocity;

        if (faceMoveDirection && movement.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement, Vector3.up);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, 10f * Time.fixedDeltaTime));
        }
    }

    Vector3 GetMoveDirection()
    {
        Vector3 forward = cameraTransform != null ? cameraTransform.forward : Vector3.forward;
        Vector3 right = cameraTransform != null ? cameraTransform.right : Vector3.right;

        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 movement = forward * moveInput.y + right * moveInput.x;
        return movement.sqrMagnitude > 1f ? movement.normalized : movement;
    }

    void UpdateStamina()
    {
        bool wantsSprint = sprintAction != null
            ? sprintAction.IsPressed()
            : Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;

        bool moving = moveInput.sqrMagnitude > 0.01f;
        IsSprinting = wantsSprint && moving && ControlEnabled && !exhausted && Stamina > 0f;

        if (IsSprinting)
        {
            Stamina = Mathf.Max(0f, Stamina - Time.deltaTime);
            if (Stamina <= 0f) exhausted = true;
        }
        else
        {
            Stamina = Mathf.Min(maxStamina, Stamina + staminaRegen * Time.deltaTime);
            if (Stamina >= minStaminaToSprint) exhausted = false;
        }
    }

    void OnCollisionStay(Collision collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y >= minGroundNormalY)
            {
                groundContact = true;
                return;
            }
        }
    }

    void UpdateAnimator()
    {
        if (animator == null) return;

        float currentSpeed = 0f;
        if (ControlEnabled)
            currentSpeed = Mathf.Min(1f, moveInput.magnitude) * (IsSprinting ? sprintMultiplier : 1f);

        AnimatorSafe.Float(animator, "Speed", currentSpeed);
        AnimatorSafe.Bool(animator, "Grounded", isGrounded);
    }
}
