using UnityEngine;

public class AutoBlinkLight : MonoBehaviour
{
    public float interval = 0.5f;
    private Light lamp;
    private float timer;

    void Start()
    {
        lamp = GetComponent<Light>();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            lamp.enabled = !lamp.enabled;
            timer = 0f;
        }
    }
}