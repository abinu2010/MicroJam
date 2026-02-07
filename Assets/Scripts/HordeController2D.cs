using UnityEngine;

public class HordeController2D : MonoBehaviour
{
    private float startDelaySeconds;
    private float baseSpeed;
    private float maxSpeed;
    private float speedRampSeconds;

    private float startTime;
    private bool started;

    public float CurrentSpeed { get; private set; }

    public void ApplyConfig(AnimalConfig config)
    {
        startDelaySeconds = config.hordeStartDelaySeconds;
        baseSpeed = config.hordeBaseSpeed;
        maxSpeed = config.hordeMaxSpeed;
        speedRampSeconds = Mathf.Max(1f, config.speedRampSeconds);

        startTime = Time.time;
        started = false;
        CurrentSpeed = 0f;
    }

    public bool HasStarted => started;

    void Update()
    {
        float elapsed = Time.time - startTime;

        if (!started)
        {
            if (elapsed >= startDelaySeconds)
            {
                started = true;
            }
            else
            {
                CurrentSpeed = 0f;
                return;
            }
        }

        float t = Mathf.Clamp01((elapsed - startDelaySeconds) / speedRampSeconds);
        CurrentSpeed = Mathf.Lerp(baseSpeed, maxSpeed, t);

        transform.position += Vector3.right * (CurrentSpeed * Time.deltaTime);
    }
}
