using UnityEngine;

public class ObstacleLifetime2D : MonoBehaviour
{
    [SerializeField] private float lifetimeSeconds = 10f;
    [SerializeField] private float driftLeftSpeed = 0f;

    private float dieTime;

    void OnEnable()
    {
        dieTime = Time.time + lifetimeSeconds;
    }

    void Update()
    {
        if (Time.time >= dieTime)
        {
            Destroy(gameObject);
        }
        if (driftLeftSpeed == 0f) return;
        transform.position += Vector3.left * (driftLeftSpeed * Time.deltaTime);
    }
}
