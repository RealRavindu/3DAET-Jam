using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Godrays : MonoBehaviour
{
    Light2D godray;
    [SerializeField] float cycleOffset, cycleSpeed;
    float time, startIntensity;
    private void Start()
    {
        godray = GetComponent<Light2D>();
        time = cycleOffset;
        startIntensity = godray.intensity;
    }
    private void Update()
    {
        time += cycleSpeed * Time.deltaTime;
        godray.intensity = startIntensity - (startIntensity * Mathf.Sin(time));
    }
}
