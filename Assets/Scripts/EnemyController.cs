using UnityEngine;

[RequireComponent(typeof(EnemyVision))]
[RequireComponent(typeof(SuspicionSystem))]
public class EnemyController : MonoBehaviour
{
    [Header("Investigation Settings")]
    public float investigateSpeed = 2f;
    public float rotateSpeed = 180f;

    [Header("State Colors")]
    public Color unawareColor = new Color(0.2f, 0.6f, 1f);
    public Color suspiciousColor = Color.yellow;
    public Color investigatingColor = new Color(1f, 0.5f, 0f);
    public Color alertColor = Color.red;

    private EnemyVision vision;
    private SuspicionSystem suspicion;
    private SpriteRenderer spriteRenderer;
    private Vector3 startPosition;
    private Quaternion startRotation;

    void Awake()
    {
        vision = GetComponent<EnemyVision>();
        suspicion = GetComponent<SuspicionSystem>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    void Update()
    {
        UpdateColor();

        bool canSee = vision != null && vision.CanSeePlayer && vision.player != null;

        if (canSee && (suspicion.CurrentState == AwarenessState.Investigating || suspicion.CurrentState == AwarenessState.Alert))
        {
            // Track live player position as long as they remain in sight
            MoveAndRotateToward(vision.player.position, stopDistance: 0.8f);
        }
        else if (suspicion.CurrentState == AwarenessState.Investigating)
        {
            // Out of sight: head to last known position
            MoveAndRotateToward(suspicion.LastKnownPosition, stopDistance: 0.3f);
        }
        else if (suspicion.CurrentState == AwarenessState.Alert)
        {
            // Out of sight while Alert: keep facing last known position until reset
            RotateToward(suspicion.LastKnownPosition);
        }
    }

    private void MoveAndRotateToward(Vector3 target, float stopDistance)
    {
        Vector2 toTarget = target - transform.position;
        RotateToward(target);

        if (toTarget.magnitude > stopDistance)
        {
            transform.position = Vector2.MoveTowards(transform.position, target, investigateSpeed * Time.deltaTime);
        }
    }

    private void RotateToward(Vector3 target)
    {
        Vector2 dir = target - transform.position;
        if (dir.sqrMagnitude < 0.001f) return;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        Quaternion targetRot = Quaternion.Euler(0f, 0f, angle);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, rotateSpeed * Time.deltaTime);
    }

    private void UpdateColor()
    {
        if (spriteRenderer == null) return;

        switch (suspicion.CurrentState)
        {
            case AwarenessState.Unaware: spriteRenderer.color = unawareColor; break;
            case AwarenessState.Suspicious: spriteRenderer.color = suspiciousColor; break;
            case AwarenessState.Investigating: spriteRenderer.color = investigatingColor; break;
            case AwarenessState.Alert: spriteRenderer.color = alertColor; break;
        }
    }

    public void ResetEnemy()
    {
        transform.position = startPosition;
        transform.rotation = startRotation;
        suspicion.ResetSuspicion();
    }
}
