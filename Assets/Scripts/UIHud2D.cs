using UnityEngine;
using UnityEngine.UI;

public class UIHud2D : MonoBehaviour
{
    [SerializeField] private Slider isolationSlider;
    [SerializeField] private Text timeText;
    [SerializeField] private Image screenFadeImage;

    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Text titleText;
    [SerializeField] private Text subText;

    [SerializeField] private IsolationSystem2D isolationSystem;

    private bool gameOverShown;

    public void SetIsolationSystem(IsolationSystem2D system)
    {
        isolationSystem = system;
    }

    public void SetTimeRemaining(float seconds)
    {
        if (timeText == null) return;

        int s = Mathf.CeilToInt(seconds);
        if (s < 0) s = 0;
        timeText.text = "Reach Destination in: " + s;
    }

    public void SetFade(float isolation01)
    {
        if (screenFadeImage == null) return;

        Color c = screenFadeImage.color;
        c.a = Mathf.Clamp01(isolation01);
        screenFadeImage.color = c;
    }

    public void SetIsolation(float isolation01)
    {
        if (isolationSlider != null)
        {
            isolationSlider.value = Mathf.Clamp01(isolation01);
        }
    }

    public void ShowGameOver(string title, string sub)
    {
        gameOverShown = true;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            gameOverPanel.transform.SetAsLastSibling();
        }

        if (screenFadeImage != null)
        {
            screenFadeImage.raycastTarget = false;
            screenFadeImage.transform.SetAsFirstSibling();
        }

        if (titleText != null) titleText.text = title;
        if (subText != null) subText.text = sub;
    }

    public void HideGameOver()
    {
        gameOverShown = false;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (isolationSystem == null) return;

        float iso = isolationSystem.Isolation01;

        SetIsolation(iso);

        if (!gameOverShown)
        {
            SetFade(iso);
        }
    }
}
