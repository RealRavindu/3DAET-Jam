using UnityEngine;

public class MovableBlock : MonoBehaviour
{
    private Rigidbody2D rb;
    private AudioSource audioSource;
    private Vector3 lastPos;
    private float volume;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        volume = audioSource.volume;
    }
    private void Update()
    {
        if(lastPos != transform.position)
        {
            audioSource.volume = volume;
        } else
        {
            audioSource.volume = 0;
        }
        lastPos = transform.position;
    }
}
