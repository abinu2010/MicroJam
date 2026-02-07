using UnityEngine;

public class ObstacleSpawner2D : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;

    private GameObject[] prefabs;
    private float spawnIntervalBase;
    private float spawnIntervalMin;
    private float spawnAheadDistance;
    private Vector2 spawnYRange;

    private float nextSpawnTime;
    private float currentInterval;

    public void ApplyConfig(AnimalConfig config)
    {
        prefabs = config.obstaclePrefabs;
        spawnIntervalBase = config.spawnIntervalBase;
        spawnIntervalMin = config.spawnIntervalMin;
        spawnAheadDistance = config.spawnAheadDistance;
        spawnYRange = config.spawnYRange;

        currentInterval = spawnIntervalBase;
        nextSpawnTime = Time.time + 0.6f;
    }

    public void TickDifficulty(float elapsedSeconds, AnimalConfig config)
    {
        float t = Mathf.Clamp01(elapsedSeconds / Mathf.Max(1f, config.speedRampSeconds));
        currentInterval = Mathf.Lerp(config.spawnIntervalBase, config.spawnIntervalMin, t);
    }

    void Update()
    {
        if (cameraTransform == null) return;
        if (prefabs == null || prefabs.Length == 0) return;
        if (Time.time < nextSpawnTime) return;

        SpawnOne();
        nextSpawnTime = Time.time + currentInterval;
    }

    void SpawnOne()
    {
        GameObject prefab = prefabs[Random.Range(0, prefabs.Length)];
        if (prefab == null) return;

        float x = cameraTransform.position.x + spawnAheadDistance;
        float y = Random.Range(spawnYRange.x, spawnYRange.y);

        GameObject o = Instantiate(prefab, new Vector3(x, y, 0f), Quaternion.identity);
        ObstacleHit2D hit = o.GetComponent<ObstacleHit2D>();
        if (hit != null) hit.SetIsolationSystem(FindObjectOfType<IsolationSystem2D>());

    }
}
