using UnityEngine;

public class BlinkOnOff : MonoBehaviour
{
    public Light lightSource;
    public float blinkInterval = 0.5f; // tempo entre piscadas

    private float timer;

    void Start()
    {
        if (lightSource == null)
            lightSource = GetComponent<Light>();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= blinkInterval)
        {
            lightSource.enabled = !lightSource.enabled;
            timer = 0f;
        }
    }
}