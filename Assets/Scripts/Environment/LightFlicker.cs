using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightFlicker : MonoBehaviour
{
    public float amount = 0.2f;
    public float speed = 8f;

    private Light2D l;
    private float baseIntensity;
    private float seed;

    private void Awake()
    {
        l = GetComponent<Light2D>();
        if (l != null) baseIntensity = l.intensity;
        seed = Random.value * 100f;
    }

    private void Update()
    {
        if (l == null) return;
        l.intensity = baseIntensity + (Mathf.PerlinNoise(seed, Time.time * speed) - 0.5f) * 2f * amount;
    }
}
