using UnityEngine;

// Put this on traps and ghosts (needs a trigger collider).
public class Hazard : MonoBehaviour
{
    public int damage = 1;

    private void OnTriggerEnter2D(Collider2D other) { Hit(other); }
    private void OnTriggerStay2D(Collider2D other) { Hit(other); }

    private void Hit(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health != null)
            health.TakeDamage(damage, transform.position);
        else if (GameManager.Instance != null)
            GameManager.Instance.Lose();
    }
}
