using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    public Action onCheckpointActivated, onFootstep;
    private AudioSource audioSource;
    [SerializeField] private AudioClip CheckpointActivation, footstepSound;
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
        audioSource.PlayOneShot(CheckpointActivation, Settings.VOLUME);
    }
    private void HandleFootstep()
    {
        audioSource.PlayOneShot(footstepSound, Settings.VOLUME);
    }
}
