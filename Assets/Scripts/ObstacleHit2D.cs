using UnityEngine;

public class ObstacleHit2D : MonoBehaviour
{
    [SerializeField] private IsolationSystem2D isolationSystem;

    public void SetIsolationSystem(IsolationSystem2D system)
    {
        isolationSystem = system;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (isolationSystem == null) return;

        isolationSystem.SpikeFromObstacle();
    }
}
