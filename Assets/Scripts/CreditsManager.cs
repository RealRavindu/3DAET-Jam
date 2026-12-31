using NUnit.Framework;
using System.Collections;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.PlayerLoop;
using UnityEngine.SceneManagement;

public class CreditsManager : MonoBehaviour
{
    private AudioSource audioSource;
    [SerializeField] AudioSource musicSource;
    [SerializeField] float waitTime, scrollSpeed = 1f;
    [SerializeField] CanvasGroup rav, lake, mark, tina, escToBack, curtains;
    [SerializeField] AudioClip ravSound, lakeSound, markSound, tinaSound;
    [SerializeField] Transform scrollTransform;
    [SerializeField] Vector3 scrollEndPos;
    private bool allowSkip = false;
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        rav.alpha = lake.alpha = mark.alpha = tina.alpha = escToBack.alpha = 0;
        StartCoroutine(creditsRoutine());
    }
    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame && allowSkip)
        {
            SceneManager.LoadScene("MainMenuScene");
        }
    }
    private IEnumerator creditsRoutine()
    {
        bool playingCredits = true;
        while (playingCredits)
        {
            yield return StartCoroutine(OpenCurtainsRoutine());
            rav.alpha = 1;
            audioSource.PlayOneShot(ravSound, Settings.SFX_VOLUME);
            yield return new WaitForSeconds(waitTime);
            lake.alpha = 1;
            audioSource.PlayOneShot(lakeSound, Settings.SFX_VOLUME);
            yield return new WaitForSeconds(waitTime);
            mark.alpha = 1;
            audioSource.PlayOneShot(markSound, Settings.SFX_VOLUME);
            yield return new WaitForSeconds(waitTime);
            tina.alpha = 1;
            audioSource.PlayOneShot(tinaSound, Settings.SFX_VOLUME);
            musicSource.volume = Settings.MUSIC_VOLUME;
            musicSource.Play();
            yield return new WaitForSeconds(waitTime);
            allowSkip = true;
            escToBack.alpha = 1;
            playingCredits = false;
            StartCoroutine(scrollCreditsRoutine());
        }
    }
    private IEnumerator scrollCreditsRoutine()
    {
        float timePassed = 0;
        Vector3 startPos = scrollTransform.position;
        while(timePassed < 92)
        {
            timePassed += Time.deltaTime;
            scrollTransform.position = Vector3.Lerp(startPos, startPos + Vector3.up*scrollEndPos.y, timePassed/92);
            yield return null;
        }
        SceneManager.LoadScene("MainMenuScene");
    }
    private IEnumerator OpenCurtainsRoutine()
    {
        float time = 0;
        while (time < 3)
        {
            time += Time.deltaTime;
            curtains.alpha = 1- (time / 3);
            yield return null;
        }
    }
}

