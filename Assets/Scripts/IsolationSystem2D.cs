using UnityEngine;

public class IsolationSystem2D : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform horde;

    private float safeDistance;
    private float maxDistance;
    private float gainPerSecond;
    private float losePerSecond;
    private float hitSpike;

    private float isolation;

    public float Isolation01 => Mathf.Clamp01(isolation);
    public bool IsFullyIsolated => isolation >= 1f;

    public void ApplyConfig(AnimalConfig config)
    {
        safeDistance = Mathf.Max(0.1f, config.safeDistanceBehindHorde);
        maxDistance = Mathf.Max(safeDistance + 0.1f, config.maxDistanceBehindHorde);
        gainPerSecond = config.isolationGainPerSecond;
        losePerSecond = config.isolationLosePerSecond;
        hitSpike = config.obstacleHitIsolationSpike;

        isolation = 0f;
    }

    public void SetTargets(Transform playerTarget, Transform hordeTarget)
    {
        player = playerTarget;
        horde = hordeTarget;
    }

    public void SpikeFromObstacle()
    {
        isolation = Mathf.Clamp01(isolation + hitSpike);
    }

    void Update()
    {
        if (player == null || horde == null) return;

        float behind = horde.position.x - player.position.x;

        if (behind <= safeDistance)
        {
            isolation -= losePerSecond * Time.deltaTime;
        }
        else
        {
            float severity01 = Mathf.Clamp01((behind - safeDistance) / (maxDistance - safeDistance));
            isolation += (gainPerSecond * (0.4f + 0.6f * severity01)) * Time.deltaTime;
        }

        isolation = Mathf.Clamp01(isolation);
    }
}
