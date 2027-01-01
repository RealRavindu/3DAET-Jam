using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance;
    InputAction moveAction;
    [SerializeField] TutorialPrompt WasdTut, leftClickTut, pushBlockTut;
    Coroutine currentTutorialCR;
    private void Start()
    {
        if(Instance != null & Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        moveAction = InputSystem.actions.FindAction("Move");
    }
    public void ShowWASDTut()
    {
        WasdTut.ShowTutorial();
        if (currentTutorialCR != null) return;
        currentTutorialCR = StartCoroutine(WhileWasdTutorialRoutine());
    }
    public void ShowLeftClickTut()
    {
        leftClickTut.ShowTutorial();
        if (currentTutorialCR != null) return;
        currentTutorialCR = StartCoroutine(WhileLeftClickTutorialRoutine());
    }
    public void ShowPushBlockTut()
    {
        pushBlockTut.ShowTutorial();
        if (currentTutorialCR != null) return;
        currentTutorialCR = StartCoroutine(WhilePushBlockTutorialRoutine());
    }
    private IEnumerator WhileWasdTutorialRoutine()
    {
        bool tutorializing = true;
        while (tutorializing)
        {
            Vector2 moveInput = Vector2.zero;
            if (moveAction == null) break;
            moveInput = moveAction.ReadValue<Vector2>();
            if (moveInput.magnitude != 0) break;
            yield return null;
        }
        WasdTut.FadeTutorial();
        currentTutorialCR = null;
    }
    private IEnumerator WhileLeftClickTutorialRoutine()
    {
        bool tutorializing = true;
        while (tutorializing)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame) break;
            yield return null;
        }
        leftClickTut.FadeTutorial();
        currentTutorialCR = null;
    }
    private IEnumerator WhilePushBlockTutorialRoutine()
    {
        bool tutorializing = true;
        while (tutorializing)
        {
            yield return new WaitForSeconds(3);
            tutorializing = false;
        }
        pushBlockTut.FadeTutorial();
        currentTutorialCR = null;
    }

}
