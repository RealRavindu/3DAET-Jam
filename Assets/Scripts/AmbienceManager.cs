using UnityEngine;

public class AmbienceManager : MonoBehaviour
{
    [SerializeField] Transform levelAmbStartWaypoint, caveAmbEndWaypoint, playerTransform;
    [SerializeField] AudioSource caveAmbience, levelAmbience;
    float caveMaxVol, levelMaxVol;
    private void Start()
    {
        caveMaxVol = caveAmbience.volume;
        levelMaxVol = levelAmbience.volume;
    }
    private void Update()
    {
        float distance = caveAmbEndWaypoint.position.x - levelAmbStartWaypoint.position.x;
        float progress = Mathf.Clamp01((playerTransform.position.x - levelAmbStartWaypoint.position.x) / distance);
        levelAmbience.volume = Settings.SFX_VOLUME * Mathf.Clamp(progress,0,levelMaxVol);
        caveAmbience.volume = Settings.SFX_VOLUME * Mathf.Clamp((1 - progress),0,caveMaxVol);
    }

}
