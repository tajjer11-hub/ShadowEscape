using UnityEngine;

public class SpriteFrameAnimator : MonoBehaviour
{
    public Sprite[] frames;
    public float fps = 6f;

    private SpriteRenderer sr;
    private float offset;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        offset = Random.value * 10f;
    }

    private void Update()
    {
        if (sr == null || frames == null || frames.Length == 0) return;
        int i = (int)((Time.time + offset) * fps) % frames.Length;
        sr.sprite = frames[i];
    }
}
