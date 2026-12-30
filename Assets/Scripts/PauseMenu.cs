using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] CanvasGroup pauseCG;
    private bool isOpen = false;
    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            isOpen = !isOpen;
            if (isOpen) pauseCG.alpha = 1;
            else pauseCG.alpha = 0;
        }
    }
}
