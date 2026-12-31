using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndCinematic : MonoBehaviour
{
    [SerializeField] Transform rollypolly;
    PlayerController player;
    [SerializeField] GameObject presetPlayerprefab;
    [SerializeField] float moveSpeed;
    [SerializeField] AudioSource music;

    [SerializeField] CanvasGroup curtains;
    Coroutine endCR;
    private void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
    }
    [ContextMenu("Start end Cinematic")]
    public void StartEndCinematic()
    {
        Debug.Log("Starting end");
        PlayerController.onDisableMovement.Invoke();
        Camera.main.transform.parent = null;
        if(endCR == null)
        {
            endCR = StartCoroutine(EndRoutine());
        }
    }
    private IEnumerator EndRoutine()
    {
        player.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        Debug.Log("calling End routine");
        Transform playerTransform = player.transform;
        float time = 0;
        while(time < 2)
        {
            time += Time.deltaTime;
            yield return null;
        }
        time = 0;
        rollypolly.localScale = new Vector3(-1, 1, 1);
        bool curtainsClosing = false;
        while (time < 7)
        {
            time += Time.deltaTime;
            if(time > 2 && !curtainsClosing)
            {
                curtainsClosing = true;
                StartCoroutine(CloseCurtainsRoutine());
            }

            playerTransform.Translate(Vector3.right * moveSpeed * Time.deltaTime, Space.World);
            rollypolly.Translate(Vector3.right * moveSpeed * Time.deltaTime, Space.World);
            yield return null;
        }
        GoToCredits();
    }
    private void GoToCredits()
    {
        SceneManager.LoadScene("Credits");
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer("Player")) StartEndCinematic();
    }
    private IEnumerator CloseCurtainsRoutine()
    {
        Debug.Log("Closing curtains");
        float timepassing = 0;
        while (timepassing < 3)
        {
            timepassing += Time.deltaTime;
            curtains.alpha = timepassing / 3;
            music.volume = Mathf.Lerp(Settings.MUSIC_VOLUME, 0, timepassing/3);
            yield return null;
        }
        curtains.alpha = 1;
    }
}
