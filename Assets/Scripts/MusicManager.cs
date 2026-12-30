using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [SerializeField] AudioClip mainMenuMusic, inGameMusic;
    private AudioSource audioSource;
    public static MusicManager Instance;
    private void Awake()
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
        Settings.onMusicVolumeChanged += HandleMusicVolumeChange;
    }
    private void OnDisable()
    {
        Settings.onMusicVolumeChanged -= HandleMusicVolumeChange;
    }
    public void PlayMainMenuMusic()
    {
        audioSource.clip = mainMenuMusic;
        audioSource.Play();
    }
    public void PlayInGameMusic()
    {
        audioSource.clip = inGameMusic;
        audioSource.Play();
    }
    private void HandleMusicVolumeChange()
    {
        audioSource.volume = Settings.MUSIC_VOLUME;
    }
}
