using UnityEngine;

public class EnemyVision : MonoBehaviour
{
    [Header("References")]
    public Transform player;

    [Header("Vision Settings")]
    public float detectionRadius = 7f;
    [Range(10f, 360f)]
    public float fovAngle = 90f;
    public float detectionSensitivity = 1f;
    public LayerMask obstacleMask;

    [Header("Debug Visuals")]
    public Color normalColor = new Color(1f, 1f, 0f, 0.25f);
    public Color spottedColor = new Color(1f, 0f, 0f, 0.4f);

    public bool CanSeePlayer { get; private set; }
    public float DistanceToPlayer { get; private set; }

    private LineRenderer fovLine;

    void Awake()
    {
        SetupFovVisualizer();
    }

    void Update()
    {
        CheckVision();
        DrawFovCone();
    }

    private void CheckVision()
    {
        CanSeePlayer = false;
        if (player == null) return;

        Vector2 enemyPos = transform.position;
        Vector2 playerPos = player.position;
        Vector2 toPlayer = playerPos - enemyPos;
        DistanceToPlayer = toPlayer.magnitude;

        // 1. Distance check
        if (DistanceToPlayer > detectionRadius) return;

        // 2. Field of View check (transform.right is the 2D forward direction)
        Vector2 forward = transform.right;
        float angleToPlayer = Vector2.Angle(forward, toPlayer.normalized);
        if (angleToPlayer > fovAngle * 0.5f) return;

        // 3. Line-of-Sight check against Obstacle layer
        RaycastHit2D hit = Physics2D.Raycast(enemyPos, toPlayer.normalized, DistanceToPlayer, obstacleMask);
        if (hit.collider != null)
        {
            // An obstacle blocked the ray before reaching the player
            return;
        }

        CanSeePlayer = true;
    }

    private void SetupFovVisualizer()
    {
        fovLine = gameObject.AddComponent<LineRenderer>();
        fovLine.useWorldSpace = true;
        fovLine.loop = true;
        fovLine.startWidth = 0.05f;
        fovLine.endWidth = 0.05f;
        fovLine.material = new Material(Shader.Find("Sprites/Default"));
        fovLine.sortingOrder = 5;
    }

    private void DrawFovCone()
    {
        if (fovLine == null) return;

        int segments = 24;
        fovLine.positionCount = segments + 2;
        Color c = CanSeePlayer ? spottedColor : normalColor;
        fovLine.startColor = c;
        fovLine.endColor = c;

        Vector3 origin = transform.position;
        fovLine.SetPosition(0, origin);

        float startAngle = -fovAngle * 0.5f;
        float angleStep = fovAngle / segments;
        float baseAngle = Mathf.Atan2(transform.right.y, transform.right.x) * Mathf.Rad2Deg;

        for (int i = 0; i <= segments; i++)
        {
            float rad = (baseAngle + startAngle + angleStep * i) * Mathf.Deg2Rad;
            Vector3 point = origin + new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * detectionRadius;
            fovLine.SetPosition(i + 1, point);
        }
    }

    // Also draw in the Scene view when selected
    void OnDrawGizmosSelected()
    {
        Gizmos.color = CanSeePlayer ? Color.red : Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
