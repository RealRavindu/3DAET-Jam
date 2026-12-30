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
    [SerializeField] CanvasGroup rav, lake, mark, tina, escToBack;
    [SerializeField] AudioClip ravSound, lakeSound, markSound, tinaSound;
    [SerializeField] Transform scrollTransform;
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        rav.alpha = lake.alpha = mark.alpha = tina.alpha = escToBack.alpha = 0;
        StartCoroutine(creditsRoutine());
    }
    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("MainMenuScene");
        }
    }
    private IEnumerator creditsRoutine()
    {
        bool playingCredits = true;
        while (playingCredits)
        {
            yield return new WaitForSeconds(waitTime);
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
            escToBack.alpha = 1;
            playingCredits = false;
            StartCoroutine(scrollCreditsRoutine());
        }
    }
    private IEnumerator scrollCreditsRoutine()
    {
        float timePassed = 0;
        while(timePassed < 10)
        {
            timePassed += Time.deltaTime;
            scrollTransform.position += Vector3.up * scrollSpeed * Time.deltaTime;
            yield return null;
        }
    }
}

