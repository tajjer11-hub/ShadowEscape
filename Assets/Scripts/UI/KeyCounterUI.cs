using UnityEngine;
using UnityEngine.UI;

public class KeyCounterUI : MonoBehaviour
{
    public Text counterText;

    private void Update()
    {
        if (counterText == null || GameManager.Instance == null) return;

        counterText.text = "KEYS " +
            GameManager.Instance.collectedKeys + "/" +
            GameManager.Instance.requiredKeys;
    }
}
