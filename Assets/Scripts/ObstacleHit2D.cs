using UnityEngine;

public class ObstacleHit2D : MonoBehaviour
{
    private IsolationSystem2D isolationSystem;

    public void SetIsolationSystem(IsolationSystem2D system)
    {
        isolationSystem = system;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerLives lives = other.GetComponent<PlayerLives>();
        if (lives != null)
        {
            lives.TakeHit();
        }

        if (isolationSystem != null)
        {
            isolationSystem.SpikeFromObstacle();
        }
    }
}
