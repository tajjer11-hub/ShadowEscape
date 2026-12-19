using UnityEngine;
using UnityEngine.UI;

public class MessageUI : MonoBehaviour
{
    private static MessageUI instance;

    public Text text;
    public string introText = "";
    public float introSeconds = 3f;

    private float hideAt;
    private float duration = 1f;

    private void Awake()
    {
        instance = this;
        if (text != null) text.enabled = false;
    }

    private void Start()
    {
        if (!string.IsNullOrEmpty(introText)) ShowInternal(introText, introSeconds);
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    public static void Show(string message, float seconds = 2f)
    {
        if (instance != null) instance.ShowInternal(message, seconds);
    }

    private void ShowInternal(string message, float seconds)
    {
        if (text == null) return;
        text.text = message;
        text.enabled = true;
        duration = Mathf.Max(0.1f, seconds);
        hideAt = Time.unscaledTime + duration;
        SetAlpha(1f);
    }

    private void Update()
    {
        if (text == null || !text.enabled) return;
        float remaining = hideAt - Time.unscaledTime;
        if (remaining <= 0f) { text.enabled = false; return; }
        SetAlpha(Mathf.Clamp01(remaining / 0.6f));
    }

    private void SetAlpha(float a)
    {
        Color c = text.color;
        c.a = a;
        text.color = c;
    }
}
