using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    [Tooltip("The platform moves from its start position to start + this offset and back.")]
    public Vector2 moveOffset = new Vector2(4f, 0f);
    public float speed = 2f;
    public float waitTime = 0.3f;

    public Vector2 Velocity { get; private set; }

    private Rigidbody2D rb;
    private Vector2 a, b;
    private bool goingToB = true;
    private float waiting;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        a = transform.position;
        b = a + moveOffset;
    }

    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        if (waiting > 0f)
        {
            waiting -= dt;
            Velocity = Vector2.zero;
            return;
        }

        Vector2 cur = rb.position;
        Vector2 target = goingToB ? b : a;
        Vector2 next = Vector2.MoveTowards(cur, target, speed * dt);
        Velocity = (next - cur) / dt;
        rb.MovePosition(next);

        if ((next - target).sqrMagnitude < 0.0001f)
        {
            goingToB = !goingToB;
            waiting = waitTime;
        }
    }
}
