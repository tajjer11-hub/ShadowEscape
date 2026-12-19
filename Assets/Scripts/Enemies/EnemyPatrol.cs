using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 2f;
    [Tooltip("The ghost patrols from its start position to start + this offset.")]
    public Vector2 patrolOffset = new Vector2(4f, 0f);
    public float bobAmplitude = 0.12f;
    public float bobSpeed = 3f;

    // Optional: use two transforms instead of the offset.
    public Transform pointA;
    public Transform pointB;

    private Vector2 a, b, pos;
    private bool goingToB = true;
    private float phase;
    private SpriteRenderer sr;

    private void Start()
    {
        if (pointA != null && pointB != null)
        {
            a = pointA.position;
            b = pointB.position;
        }
        else
        {
            a = transform.position;
            b = a + patrolOffset;
        }
        pos = a;
        phase = Random.value * 6.28f;
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        Vector2 target = goingToB ? b : a;
        pos = Vector2.MoveTowards(pos, target, speed * Time.deltaTime);
        if ((pos - target).sqrMagnitude < 0.0025f) goingToB = !goingToB;

        float bob = Mathf.Sin(Time.time * bobSpeed + phase) * bobAmplitude;
        transform.position = new Vector3(pos.x, pos.y + bob, transform.position.z);

        float dx = target.x - pos.x;
        if (sr != null && Mathf.Abs(dx) > 0.01f) sr.flipX = dx < 0f;
    }
}
