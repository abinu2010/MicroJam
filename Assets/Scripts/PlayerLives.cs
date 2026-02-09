using UnityEngine;

public class PlayerLives : MonoBehaviour
{
    [SerializeField] private int maxLives = 3;

    private int currentLives;
    private GameManager2D gameManager;

    public int CurrentLives => currentLives;
    public int MaxLives => maxLives;

    void Awake()
    {
        currentLives = maxLives;
    }

    public void SetGameManager(GameManager2D manager)
    {
        gameManager = manager;
    }

    public void ResetLives()
    {
        currentLives = maxLives;
    }

    public void TakeHit()
    {
        if (currentLives <= 0) return;

        currentLives -= 1;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayObstacleHit();
        }

        if (currentLives <= 0)
        {
            currentLives = 0;
            if (gameManager != null)
            {
                gameManager.ForceLoseByHit();
            }
        }
    }
}
