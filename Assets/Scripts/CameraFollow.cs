using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 6f;
    public Vector3 offset = new Vector3(0f, 1.5f, -10f);

    [Header("Level bounds")]
    public bool useBounds = true;
    public float minX = -100f;
    public float maxX = 100f;
    public float minY = -100f;
    public float maxY = 100f;

    private Camera cam;

    private void Start()
    {
        cam = GetComponent<Camera>();
        if (target == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) target = p.transform;
        }
        if (target != null) transform.position = Clamp(Desired());
    }

    private Vector3 Desired()
    {
        Vector3 d = target.position + offset;
        d.z = -10f;
        return d;
    }

    private Vector3 Clamp(Vector3 p)
    {
        if (!useBounds || cam == null) return p;
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        float loX = minX + halfW, hiX = maxX - halfW;
        float loY = minY + halfH, hiY = maxY - halfH;
        p.x = loX > hiX ? (minX + maxX) * 0.5f : Mathf.Clamp(p.x, loX, hiX);
        p.y = loY > hiY ? (minY + maxY) * 0.5f : Mathf.Clamp(p.y, loY, hiY);
        return p;
    }

    private void LateUpdate()
    {
        if (target == null) return;
        Vector3 desired = Clamp(Desired());
        float t = 1f - Mathf.Exp(-smoothSpeed * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, desired, t);
    }
}
