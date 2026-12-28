using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 4f;
    public float runSpeed = 7f;

    [Header("Suspicious Action Settings")]
    public KeyCode suspiciousActionKey = KeyCode.E;
    public float suspiciousActionRadius = 8f;
    public float suspiciousActionCooldown = 1.0f;

    public bool IsRunning { get; private set; }
    public bool IsMoving { get; private set; }
    public string CurrentMode { get; private set; } = "Idle";

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector3 startPosition;
    private float lastActionTime = -10f;

    // Fired so nearby enemies can react to the suspicious action
    public static event System.Action<Vector3, float> OnSuspiciousAction;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        moveInput = new Vector2(x, y).normalized;

        IsMoving = moveInput.sqrMagnitude > 0.01f;
        IsRunning = IsMoving && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));

        if (!IsMoving)
            CurrentMode = "Idle";
        else if (IsRunning)
            CurrentMode = "Running";
        else
            CurrentMode = "Walking";

        // Perform suspicious action (e.g., making noise / tampering)
        if (Input.GetKeyDown(suspiciousActionKey) && Time.time >= lastActionTime + suspiciousActionCooldown)
        {
            lastActionTime = Time.time;
            CurrentMode = "Suspicious Action!";
            OnSuspiciousAction?.Invoke(transform.position, suspiciousActionRadius);
            Debug.Log("[Player] Performed suspicious action!");
        }
    }

    void FixedUpdate()
    {
        float speed = IsRunning ? runSpeed : walkSpeed;
        rb.linearVelocity = moveInput * speed;
    }

    public void ResetPlayer()
    {
        transform.position = startPosition;
        rb.linearVelocity = Vector2.zero;
        moveInput = Vector2.zero;
        CurrentMode = "Idle";
    }
}
