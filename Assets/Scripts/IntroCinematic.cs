using System;
using System.Collections;
using UnityEngine;

public class IntroCinematic : MonoBehaviour
{
    public static Action onMoveCamToPlayer;
    [SerializeField] CanvasGroup curtains;
    [SerializeField] float introSequenceDuration, increasedFOV = 15f;
    [SerializeField] Transform camIntroWaypoint, camPlayerPos;
    [Header("After intro sequence and roll away")]
    [SerializeField] float camMoveToPlayerSpeed = 3f;
    [SerializeField] RollyPolly rollypolly;

    private void Start()
    {
        StartIntroSequence();
    }
    private void OnEnable()
    {
        onMoveCamToPlayer += HandleMoveCamBackToPlayer;
    }
    private void OnDisable()
    {
        onMoveCamToPlayer -= HandleMoveCamBackToPlayer;
    }
    [ContextMenu("Start intro sequence")]
    public void StartIntroSequence()
    {
        curtains.alpha = 1;
        PlayerController.onDisableMovement.Invoke();
        StartCoroutine(openCurtainsRoutine());
    }
    private IEnumerator openCurtainsRoutine()
    {
        Camera.main.transform.position = camIntroWaypoint.position;
        float timePassed = 0;
        float startingFov = Camera.main.fieldOfView;
        Debug.Log(Camera.main.fieldOfView);
        Camera.main.fieldOfView = startingFov + increasedFOV;
        Debug.Log(Camera.main.fieldOfView);
        while(timePassed < introSequenceDuration + 1)
        {
            timePassed += Time.deltaTime;
            curtains.alpha = 1- timePassed / introSequenceDuration;
            Camera.main.fieldOfView = Mathf.Lerp(startingFov + increasedFOV, startingFov, timePassed / introSequenceDuration);
            yield return null;
        }

        //any dialogue should happen here
        rollypolly.StartRolling();
    }
    public void HandleMoveCamBackToPlayer()
    {
        StartCoroutine(moveCamToPlayerPosition());
        TutorialManager.Instance.ShowWASDTut();
    }
    private IEnumerator moveCamToPlayerPosition()
    {
        PlayerController.onEnableMovement.Invoke();
        Transform camTransform = Camera.main.transform;
        float timePassed = 0;
        Vector3 startPos = camTransform.position;
        while(timePassed < 1)
        {
            timePassed += Time.deltaTime * camMoveToPlayerSpeed;
            camTransform.position = Vector3.Lerp(startPos, camPlayerPos.position, timePassed);
            yield return null;
        }

    }
}
