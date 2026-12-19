using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    public float invulnerableTime = 1.2f;
    public float killY = -12f;

    public int CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }

    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private PlayerMovement movement;
    private float invulnerableUntil;

    private void Awake()
    {
        CurrentHealth = maxHealth;
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (IsDead) return;

        if (transform.position.y < killY)
        {
            CurrentHealth = 0;
            Die();
            return;
        }

        if (sr != null)
            sr.enabled = Time.time >= invulnerableUntil || ((int)(Time.time * 20f) % 2 == 0);
    }

    public void TakeDamage(int amount)
    {
        TakeDamage(amount, transform.position + Vector3.left);
    }

    public void TakeDamage(int amount, Vector2 sourcePosition)
    {
        if (IsDead || Time.time < invulnerableUntil) return;

        CurrentHealth -= amount;
        invulnerableUntil = Time.time + invulnerableTime;
        AudioManager.Play("hurt");
        FX.Burst(transform.position, new Color(0.9f, 0.2f, 0.25f, 1f), 14, 4f);

        if (CurrentHealth <= 0)
        {
            Die();
            return;
        }

        float dir = transform.position.x >= sourcePosition.x ? 1f : -1f;
        if (rb != null) rb.velocity = new Vector2(dir * 6f, 8f);
        if (movement != null) movement.Stun(0.25f);
    }

    private void Die()
    {
        if (IsDead) return;
        IsDead = true;
        AudioManager.Play("die");
        FX.Burst(transform.position, new Color(0.9f, 0.2f, 0.25f, 1f), 30, 6f, 0.18f, 0.9f);

        if (movement != null) movement.controlEnabled = false;
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.simulated = false;
        }
        if (sr != null) sr.enabled = false;

        Invoke(nameof(Finish), 0.9f);
    }

    private void Finish()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.Lose();
    }
}
