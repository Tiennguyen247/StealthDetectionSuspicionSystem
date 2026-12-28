using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SuspicionUI : MonoBehaviour
{
    [Header("References")]
    public PlayerController player;
    public EnemyController[] enemies;
    public Slider suspicionBar;
    public TMP_Text statusText;

    void Update()
    {
        // Press R to reset the entire experiment
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetExperiment();
        }

        EnemyController target = GetHighestSuspicionOrNearestEnemy();
        if (target == null || player == null) return;

        SuspicionSystem sus = target.GetComponent<SuspicionSystem>();
        EnemyVision vis = target.GetComponent<EnemyVision>();

        if (suspicionBar != null)
        {
            suspicionBar.value = sus.CurrentSuspicion;
        }

        if (statusText != null)
        {
            statusText.text =
                $"<b>Tracked Enemy:</b> {target.name}\n" +
                $"<b>State:</b> {sus.CurrentState}\n" +
                $"<b>Suspicion:</b> {sus.CurrentSuspicion:F0}%\n" +
                $"<b>Player Visible:</b> {(vis.CanSeePlayer ? "YES" : "NO")}\n" +
                $"<b>Distance:</b> {vis.DistanceToPlayer:F1}m\n" +
                $"<b>Player Mode:</b> {player.CurrentMode}\n" +
                $"<i>[WASD] Move | [Shift] Run | [E] Action | [R] Reset</i>";
        }
    }

    private EnemyController GetHighestSuspicionOrNearestEnemy()
    {
        if (enemies == null || enemies.Length == 0) return null;

        EnemyController best = enemies[0];
        float bestScore = -1f;

        foreach (var e in enemies)
        {
            if (e == null) continue;
            float s = e.GetComponent<SuspicionSystem>().CurrentSuspicion;
            if (s > bestScore)
            {
                bestScore = s;
                best = e;
            }
        }
        return best;
    }

    public void ResetExperiment()
    {
        if (player != null) player.ResetPlayer();
        foreach (var e in enemies)
        {
            if (e != null) e.ResetEnemy();
        }
        Debug.Log("[Experiment] Reset complete.");
    }
}
