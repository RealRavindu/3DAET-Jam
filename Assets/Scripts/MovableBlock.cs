using System.Collections;
using UnityEngine;

public class MovableBlock : MonoBehaviour
{
    private Rigidbody2D rb;
    private AudioSource audioSource;
    private Vector3 lastPos;
    [SerializeField] float volDelta;
    private float targVol, currentVol;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        targVol = audioSource.volume;
        StartCoroutine(startVolShutUp());
    }
    private IEnumerator startVolShutUp()
    {
        while (true)
        {
            yield return new WaitForSeconds(1);
            audioSource.Play();
            break;
        }
    }
    private void Update()
    {
        if(lastPos != transform.position)
        {
            currentVol = targVol;
        } else
        {
            currentVol -= volDelta;
        }
        currentVol = Mathf.Clamp01(currentVol);
        audioSource.volume = currentVol;
        lastPos = transform.position;
    }
}
