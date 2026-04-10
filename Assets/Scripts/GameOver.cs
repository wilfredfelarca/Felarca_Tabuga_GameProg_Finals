using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    // Call this from the Play Again button
    public void PlayAgain()
    {
        // Replace "MainGameScene" with the exact name of your game scene
        SceneManager.LoadScene("Main");
    }

    // Call this from the Quit button
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}