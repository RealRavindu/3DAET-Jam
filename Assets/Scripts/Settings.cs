using System;
using UnityEngine;

public static class Settings
{
    public static float SFX_VOLUME = 1;
    public static float MUSIC_VOLUME = 1;
    public static Vector3 checkpointPos = new Vector3(-17.3400002f, -1.60000002f, 0);
    public static Action onSFXVolumeChanged, onMusicVolumeChanged;
    public static void HandleSFXVolumeChange(float newVolume)
    {
        SFX_VOLUME = newVolume;
        onSFXVolumeChanged?.Invoke();
    }
    public static void HandleMusicVolumeChange(float newVolume)
    {
        MUSIC_VOLUME = newVolume;
        onMusicVolumeChanged?.Invoke();
    }
}
