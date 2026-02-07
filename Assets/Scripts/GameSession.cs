using UnityEngine;

public class GameSession : MonoBehaviour
{
    public static GameSession Instance { get; private set; }

    public AnimalType SelectedAnimal { get; private set; } = AnimalType.Bird;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetAnimal(AnimalType animalType)
    {
        SelectedAnimal = animalType;
    }
}
