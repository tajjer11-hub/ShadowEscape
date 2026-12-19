using UnityEngine;

public class KeyCollectible : MonoBehaviour
{
    public float bobHeight = 0.15f;
    public float bobSpeed = 3f;

    private Vector3 startPos;
    private float phase;
    private bool taken;

    private void Start()
    {
        startPos = transform.position;
        phase = Random.value * 6.28f;
    }

    private void Update()
    {
        transform.position = startPos + Vector3.up * (Mathf.Sin(Time.time * bobSpeed + phase) * bobHeight);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (taken || !other.CompareTag("Player")) return;
        taken = true;

        if (GameManager.Instance != null)
            GameManager.Instance.AddKey();

        AudioManager.Play("key");
        FX.Burst(transform.position, new Color(1f, 0.85f, 0.25f, 1f), 22, 4.5f, 0.14f, 0.7f, 0.2f);
        Destroy(gameObject);
    }
}
