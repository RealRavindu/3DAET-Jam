using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.Splines;

public class RollyPolly : MonoBehaviour
{
    SpriteRenderer sr;
    [SerializeField] float rotateSpeed, jumpSpeed, fallSpeed, rollSpeed;
    [SerializeField] SplineContainer path;
    [SerializeField] AnimationCurve jumpSpeedDecelCurve;
    [SerializeField] List<Sprite> spritesList = new List<Sprite>();
    [SerializeField] AudioClip jumpSFX, transformingSFX, rollingSFX;
    AudioSource audioSource;
    Coroutine spinningCR;
    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        sr.sprite = spritesList[0];
    }
    [ContextMenu("StartRolling")]
    public void StartRolling()
    {
        StartCoroutine(RollAwayRoutine());
    }
    private IEnumerator RollAwayRoutine()
    {
        float progress = 0;
        audioSource.PlayOneShot(jumpSFX, Settings.SFX_VOLUME);
        while (progress < 1)
        {
            transform.localScale = new Vector3(-1, 1, 1);
            sr.sprite = spritesList[1];
            progress += jumpSpeed * Time.deltaTime;
            transform.position = path.EvaluatePosition(0, progress);
            yield return null;
        }
        float timePassed = 0;
        while (timePassed < 0.3f)
        {
            timePassed += Time.deltaTime;
            yield return null;
        }
        audioSource.PlayOneShot(transformingSFX, Settings.SFX_VOLUME);
        sr.sprite = spritesList[2];
        timePassed = 0;
        while (timePassed < 0.2f)
        {
            timePassed += Time.deltaTime;
            yield return null;
        }
        spinningCR = StartCoroutine(spinningRoutine());
        audioSource.clip = rollingSFX;
        audioSource.Play();
        progress = 0;
        while (progress < 1)
        {
            progress += fallSpeed * Time.deltaTime;
            transform.position = path.EvaluatePosition(1, progress);
            yield return null;
        }
        progress = 0;
        bool camUnlocked = false;
        while (progress < 1)
        {
            audioSource.volume = 1 - progress;
            progress += rollSpeed * Time.deltaTime;
            if(progress > 0.2f && !camUnlocked)
            {
                camUnlocked = true;
                IntroCinematic.onMoveCamToPlayer.Invoke();
            }
            transform.position = path.EvaluatePosition(2, progress);
            yield return null;
        }
        sr.sprite = spritesList[0];
        StopCoroutine(spinningCR);
        transform.localScale = new Vector3(1, 1, 1);
    }
    private IEnumerator spinningRoutine()
    {
        while (true)
        {
            transform.RotateAround(transform.position, Vector3.up, rotateSpeed * Time.deltaTime);
            yield return null;
        }
    }
}
