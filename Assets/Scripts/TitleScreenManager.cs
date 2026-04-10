using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitleScreenManager : MonoBehaviour
{
    public Button startButton;

    void Start()
    {
        
        startButton.onClick.AddListener(StartGame);
    }

    void StartGame()
    {
        
        SceneManager.LoadScene("Main");
    }
}