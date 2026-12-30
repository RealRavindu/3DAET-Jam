using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    public Action onCheckpointActivated, onFootstep;
    private AudioSource audioSource;
    public AudioClip CheckpointActivationSound, footstepSound;
    private void Start()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        audioSource = GetComponent<AudioSource>();
    }
    private void OnEnable()
    {
        onCheckpointActivated += HandleCheckpointActivated;
        onFootstep += HandleFootstep;
    }
    private void OnDisable()
    {
        onCheckpointActivated -= HandleCheckpointActivated;
        onFootstep -= HandleFootstep;
    }
    private void HandleCheckpointActivated()
    {
        audioSource.PlayOneShot(CheckpointActivationSound, Settings.SFX_VOLUME);
    }
    private void HandleFootstep()
    {
        audioSource.PlayOneShot(footstepSound, Settings.SFX_VOLUME);
    }
}
