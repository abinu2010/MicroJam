using UnityEngine;
using UnityEngine.UI;

public class LivesUI : MonoBehaviour
{
    [SerializeField] private Image[] hearts;

    private PlayerLives playerLives;

    public void SetPlayerLives(PlayerLives lives)
    {
        playerLives = lives;
        Refresh();
    }

    void Update()
    {
        if (playerLives == null) return;
        Refresh();
    }

    void Refresh()
    {
        if (hearts == null || hearts.Length == 0) return;

        int alive = playerLives != null ? playerLives.CurrentLives : 0;

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] == null) continue;
            hearts[i].enabled = i < alive;
        }
    }
}
