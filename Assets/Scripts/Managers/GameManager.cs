using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public static string LastLevel = "Level01";

    [Header("Progress")]
    public int requiredKeys = 3;
    public int collectedKeys = 0;

    [Header("Scenes")]
    public string winSceneName = "Win";
    public string loseSceneName = "Lose";

    public bool IsPaused { get; private set; }
    public bool GameEnded { get; private set; }

    private void Awake()
    {
        Instance = this;
        collectedKeys = 0;
        IsPaused = false;
        GameEnded = false;
        Time.timeScale = 1f;
        LastLevel = SceneManager.GetActiveScene().name;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void AddKey()
    {
        collectedKeys++;
        if (collectedKeys >= requiredKeys)
            MessageUI.Show("ALL KEYS FOUND! REACH THE DOOR", 3f);
        else
            MessageUI.Show("KEY " + collectedKeys + "/" + requiredKeys, 1.5f);
    }

    public bool HasEnoughKeys()
    {
        return collectedKeys >= requiredKeys;
    }

    public void Win()
    {
        if (GameEnded) return;
        GameEnded = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(winSceneName);
    }

    public void Lose()
    {
        if (GameEnded) return;
        GameEnded = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(loseSceneName);
    }

    public void TogglePause()
    {
        IsPaused = !IsPaused;
        Time.timeScale = IsPaused ? 0f : 1f;
    }

    public void ResetProgress()
    {
        collectedKeys = 0;
        IsPaused = false;
        Time.timeScale = 1f;
    }
}
