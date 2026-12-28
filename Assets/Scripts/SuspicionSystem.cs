using UnityEngine;

public enum AwarenessState
{
    Unaware,
    Suspicious,
    Investigating,
    Alert
}

[RequireComponent(typeof(EnemyVision))]
public class SuspicionSystem : MonoBehaviour
{
    [Header("Suspicion Rates (per second)")]
    public float normalIncreaseRate = 18f;
    public float runningIncreaseRate = 40f;
    public float suspiciousActionBonus = 35f;
    public float decreaseRate = 15f;

    [Header("State Thresholds")]
    [Range(10f, 95f)]
    public float investigationThreshold = 50f;

    public float CurrentSuspicion { get; private set; } = 0f;
    public AwarenessState CurrentState { get; private set; } = AwarenessState.Unaware;
    public Vector3 LastKnownPosition { get; private set; }

    private EnemyVision vision;
    private PlayerController playerController;

    void Awake()
    {
        vision = GetComponent<EnemyVision>();
        if (vision.player != null)
            playerController = vision.player.GetComponent<PlayerController>();
    }

    void OnEnable()
    {
        PlayerController.OnSuspiciousAction += HandleSuspiciousAction;
    }

    void OnDisable()
    {
        PlayerController.OnSuspiciousAction -= HandleSuspiciousAction;
    }

    void Update()
    {
        if (vision.CanSeePlayer && vision.player != null)
        {
            LastKnownPosition = vision.player.position;
        }

        if (CurrentState == AwarenessState.Alert)
        {
            return;
        }

        if (vision.CanSeePlayer)
        {
            float baseRate = (playerController != null && playerController.IsRunning)
                ? runningIncreaseRate
                : normalIncreaseRate;

            CurrentSuspicion += baseRate * vision.detectionSensitivity * Time.deltaTime;
        }
        else
        {
            CurrentSuspicion -= decreaseRate * Time.deltaTime;
        }

        CurrentSuspicion = Mathf.Clamp(CurrentSuspicion, 0f, 100f);
        UpdateState();
    }

    private void HandleSuspiciousAction(Vector3 actionPos, float actionRadius)
    {
        if (CurrentState == AwarenessState.Alert) return;

        float dist = Vector2.Distance(transform.position, actionPos);
        if (dist <= actionRadius)
        {
            LastKnownPosition = actionPos;
            CurrentSuspicion = Mathf.Clamp(CurrentSuspicion + suspiciousActionBonus, 0f, 100f);
            UpdateState();
        }
    }

    private void UpdateState()
    {
        if (CurrentSuspicion >= 100f)
        {
            CurrentState = AwarenessState.Alert;
        }
        else if (CurrentSuspicion >= investigationThreshold)
        {
            CurrentState = AwarenessState.Investigating;
        }
        else if (CurrentSuspicion > 0f)
        {
            CurrentState = AwarenessState.Suspicious;
        }
        else
        {
            CurrentState = AwarenessState.Unaware;
        }
    }

    public void ResetSuspicion()
    {
        CurrentSuspicion = 0f;
        CurrentState = AwarenessState.Unaware;
        LastKnownPosition = transform.position;
    }
}
