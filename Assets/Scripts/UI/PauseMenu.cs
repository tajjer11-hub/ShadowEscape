using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject panel;
    public string menuSceneName = "MainMenu";

    private bool paused;

    private void Start()
    {
        if (panel != null) panel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.pKey.wasPressedThisFrame))
            Toggle();
    }

    public void Toggle()
    {
        SetPaused(!paused);
    }

    public void Resume()
    {
        SetPaused(false);
    }

    private void SetPaused(bool value)
    {
        paused = value;
        if (panel != null) panel.SetActive(value);
        AudioManager.Play("click", 0.6f);

        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.IsPaused != value) GameManager.Instance.TogglePause();
        }
        else
        {
            Time.timeScale = value ? 0f : 1f;
        }
    }

    public void Restart()
    {
        AudioManager.Play("click", 0.6f);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ToMainMenu()
    {
        AudioManager.Play("click", 0.6f);
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}
