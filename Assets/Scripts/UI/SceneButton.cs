using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneButton : MonoBehaviour
{
    public string sceneName;

    public void LoadScene()
    {
        AudioManager.Play("click", 0.6f);
        Time.timeScale = 1f;
        if (!string.IsNullOrWhiteSpace(sceneName))
            SceneManager.LoadScene(sceneName);
    }

    // Used by the Lose screen: reload the level the player died in.
    public void RetryLastLevel()
    {
        AudioManager.Play("click", 0.6f);
        Time.timeScale = 1f;
        SceneManager.LoadScene(GameManager.LastLevel);
    }

    public void QuitGame()
    {
        AudioManager.Play("click", 0.6f);
        Application.Quit();
        Debug.Log("Quit requested.");
    }

    public void TogglePause()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.TogglePause();
    }
}
