using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager2D : MonoBehaviour
{
    [SerializeField] private AnimalConfig birdConfig;
    [SerializeField] private AnimalConfig fishConfig;
    [SerializeField] private AnimalConfig mammalConfig;

    [SerializeField] private Transform backgroundTarget;
    [SerializeField] private Transform hordeRoot;
    [SerializeField] private Transform hordeVisualRoot;

    [SerializeField] private Transform playerRoot;
    [SerializeField] private Transform playerVisualRoot;

    [SerializeField] private CameraFollowHorde2D cameraFollow;
    [SerializeField] private HordeController2D hordeController;
    [SerializeField] private PlayerController2D playerController;

    [SerializeField] private IsolationSystem2D isolationSystem;
    [SerializeField] private ObstacleSpawner2D spawner;
    [SerializeField] private UIHud2D hud;

    private AnimalConfig activeConfig;
    [SerializeField] private LivesUI livesUI;

    private float startTime;
    private bool ended;

    void Start()
    {
        Time.timeScale = 1f;

        activeConfig = ResolveConfig();
        Debug.Log("Selected: " + (GameSession.Instance != null ? GameSession.Instance.SelectedAnimal.ToString() : "NoSession") + " Config: " + (activeConfig != null ? activeConfig.name : "None"));

        ApplyConfig(activeConfig);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGameMusic();
        }

        startTime = Time.time;
        ended = false;
        hud.HideGameOver();
    }

    void Update()
    {
        if (ended) return;

        float elapsed = Time.time - startTime;
        float remaining = activeConfig.roundSeconds - elapsed;

        hud.SetTimeRemaining(remaining);
        spawner.TickDifficulty(elapsed, activeConfig);

        if (isolationSystem.IsFullyIsolated)
        {
            EndLose();
            return;
        }

        if (remaining <= 0f)
        {
            EndWin();
        }
    }

    AnimalConfig ResolveConfig()
    {
        AnimalType selected = GameSession.Instance != null ? GameSession.Instance.SelectedAnimal : AnimalType.Bird;

        if (selected == AnimalType.Fish) return fishConfig;
        if (selected == AnimalType.Mammal) return mammalConfig;
        return birdConfig;
        // return fishConfig;
    }

    void ApplyConfig(AnimalConfig config)
    {
        if (backgroundTarget != null)
        {
            SpriteRenderer sr = backgroundTarget.GetComponent<SpriteRenderer>();
            if (sr != null && config.backgroundSprite != null)
            {
                sr.sprite = config.backgroundSprite;
            }
        }

        SpawnVisual(hordeVisualRoot, config.hordeVisualPrefab);
        SpawnVisual(playerVisualRoot, config.playerVisualPrefab);

        hordeController.ApplyConfig(config);
        cameraFollow.SetTarget(hordeRoot);

        playerController.ApplyConfig(config);

        isolationSystem.ApplyConfig(config);
        isolationSystem.SetTargets(playerRoot, hordeRoot);

        hud.SetIsolationSystem(isolationSystem);

        spawner.ApplyConfig(config);

        PositionPlayerNearHorde();
        PlayerLives lives = playerRoot.GetComponent<PlayerLives>();
        if (lives != null)
        {
            lives.SetGameManager(this);
            lives.ResetLives();
            if (livesUI != null) livesUI.SetPlayerLives(lives);
        }

    }

    void PositionPlayerNearHorde()
    {
        if (playerRoot == null || hordeRoot == null) return;

        Vector3 p = playerRoot.position;
        p.x = hordeRoot.position.x - 1.5f;
        playerRoot.position = p;
    }

    void SpawnVisual(Transform root, GameObject prefab)
    {
        if (root == null) return;

        for (int i = root.childCount - 1; i >= 0; i--)
        {
            Destroy(root.GetChild(i).gameObject);
        }

        if (prefab == null) return;

        GameObject instance = Instantiate(prefab, root);
        instance.transform.localPosition = Vector3.zero;
    }

    public void ForceLoseByHit()
    {
        if (ended) return;
        ended = true;
        Time.timeScale = 0f;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayLoseSound();
        }

        hud.ShowGameOver("You are lost and isolated", "You ran out of lives");
    }

    void EndLose()
    {
        ended = true;
        Time.timeScale = 0f;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayLoseSound();
        }

        hud.ShowGameOver("You are lost and isolated", "You got left behind");
    }

    void EndWin()
    {
        ended = true;
        Time.timeScale = 0f;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayWinSound();
        }

        hud.ShowGameOver("Migration complete", "You stayed with the horde");
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
