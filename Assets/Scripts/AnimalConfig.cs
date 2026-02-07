using UnityEngine;

[CreateAssetMenu(menuName = "GGJ/Animal Config")]
public class AnimalConfig : ScriptableObject
{
    public AnimalType animalType;

    [Header("Round")]
    public float roundSeconds = 120f;
    public float hordeStartDelaySeconds = 2.5f;

    [Header("Horde Movement")]
    public float hordeBaseSpeed = 6f;
    public float hordeMaxSpeed = 10f;
    public float speedRampSeconds = 120f;

    [Header("Player Movement")]
    public float playerHorizontalSpeed = 7f;
    public float playerVerticalSpeed = 7f;
    public float jumpForce = 9f;
    public float dashImpulse = 6f;
    public float sprintMultiplier = 1.35f;

    [Header("Isolation")]
    public float safeDistanceBehindHorde = 3.0f;
    public float maxDistanceBehindHorde = 10.0f;
    public float isolationGainPerSecond = 0.35f;
    public float isolationLosePerSecond = 0.55f;
    public float obstacleHitIsolationSpike = 0.18f;

    [Header("Spawning")]
    public GameObject[] obstaclePrefabs;
    public float spawnIntervalBase = 1.2f;
    public float spawnIntervalMin = 0.55f;
    public float spawnAheadDistance = 18f;
    public Vector2 spawnYRange = new Vector2(-3.5f, 3.5f);

    [Header("Visuals")]
    public Sprite backgroundSprite;
    public GameObject hordeVisualPrefab;
    public GameObject playerVisualPrefab;
}
