using UnityEngine;

public class LevelMusic : MonoBehaviour
{
    AudioSource audioSource;
    bool alreadyActivated;
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer("Player") && !alreadyActivated)
        {
            alreadyActivated = true;
            StartMusic();
            TutorialManager.Instance.ShowLeftClickTut();
        }
    }
    private void StartMusic()
    {
        audioSource.Play();
    }
    private void OnEnable()
    {
        Settings.onMusicVolumeChanged += HandleMusicVolumeChange;
    }
    private void OnDisable()
    {
        Settings.onMusicVolumeChanged -= HandleMusicVolumeChange;
    }
    private void HandleMusicVolumeChange()
    {
        audioSource.volume = Settings.MUSIC_VOLUME;
    }
}
