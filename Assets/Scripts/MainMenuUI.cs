using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Main";

    private void Start()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMenuMusic();
        }
    }

    public void PickFish()
    {
        GameSession.Instance.SetAnimal(AnimalType.Fish);
        SceneManager.LoadScene(gameSceneName);
    }

    public void PickBird()
    {
        GameSession.Instance.SetAnimal(AnimalType.Bird);
        SceneManager.LoadScene(gameSceneName);
    }

    public void PickMammal()
    {
        GameSession.Instance.SetAnimal(AnimalType.Mammal);
        SceneManager.LoadScene(gameSceneName);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
