using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [SerializeField] AudioClip Music;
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
    private void Start()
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
