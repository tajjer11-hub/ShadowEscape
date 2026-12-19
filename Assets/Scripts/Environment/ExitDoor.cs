using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoor : MonoBehaviour
{
    public string nextSceneName = "Level02";
    public bool loadWinSceneWhenFinished = false;

    public Sprite closedSprite;
    public Sprite openSprite;
    public GameObject openEffects;

    private SpriteRenderer sr;
    private bool opened;
    private bool leaving;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (openEffects != null) openEffects.SetActive(false);
    }

    private void Update()
    {
        if (opened || GameManager.Instance == null) return;
        if (GameManager.Instance.HasEnoughKeys())
        {
            opened = true;
            if (sr != null && openSprite != null) sr.sprite = openSprite;
            if (openEffects != null) openEffects.SetActive(true);
            AudioManager.Play("door");
            FX.Burst(transform.position, new Color(1f, 0.95f, 0.6f, 1f), 24, 3f, 0.12f, 0.8f, -0.1f);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (leaving || !other.CompareTag("Player")) return;

        if (GameManager.Instance == null)
        {
            Debug.LogWarning("Add a GameManager to the scene.");
            return;
        }

        if (!GameManager.Instance.HasEnoughKeys())
        {
            int missing = GameManager.Instance.requiredKeys - GameManager.Instance.collectedKeys;
            MessageUI.Show("YOU NEED " + missing + " MORE KEY" + (missing > 1 ? "S" : "") + "!", 2f);
            return;
        }

        leaving = true;
        if (loadWinSceneWhenFinished)
            GameManager.Instance.Win();
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
