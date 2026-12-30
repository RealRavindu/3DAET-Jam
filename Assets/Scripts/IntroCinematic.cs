using System.Collections;
using UnityEngine;

public class IntroCinematic : MonoBehaviour
{
    [SerializeField] CanvasGroup curtains;
    [SerializeField] float introSequenceDuration, increasedFOV = 15f;

    private void Start()
    {
        StartIntroSequence();
    }
    [ContextMenu("Start intro sequence")]
    public void StartIntroSequence()
    {
        curtains.alpha = 1;
        StartCoroutine(openCurtainsRoutine());
    }
    private IEnumerator openCurtainsRoutine()
    {
        float timePassed = 0;
        float startingFov = Camera.main.fieldOfView;
        Debug.Log(Camera.main.fieldOfView);
        Camera.main.fieldOfView = startingFov + increasedFOV;
        Debug.Log(Camera.main.fieldOfView);
        while(timePassed < introSequenceDuration)
        {
            timePassed += Time.deltaTime;
            curtains.alpha = 1- timePassed / introSequenceDuration;
            Camera.main.fieldOfView = Mathf.Lerp(startingFov + increasedFOV, startingFov, timePassed / introSequenceDuration);
            yield return null;
        }
    }
}
