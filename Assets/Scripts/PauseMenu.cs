using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] CanvasGroup pauseCG;
    [SerializeField] Slider volumeSlider;
    private bool isOpen = false;
    private void OnEnable()
    {
        volumeSlider.onValueChanged.AddListener(HandleVolChanged);
    }
    private void OnDisable()
    {
        volumeSlider.onValueChanged.RemoveListener(HandleVolChanged);
    }
    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            isOpen = !isOpen;
            if (isOpen) EnablePauseMenu();
            else DisablePauseMenu();
        }
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("Joint Test");
        }
    }
    private void EnablePauseMenu()
    {
        pauseCG.alpha = 1;
        Time.timeScale = 0;
        Cursor.visible = true;
    }
    private void DisablePauseMenu()
    {
        Cursor.visible = false;
        pauseCG.alpha = 0;
        Time.timeScale = 1;
    }
    public void HandleVolChanged(float value)
    {
        Settings.VOLUME = value;
    }
    public void ClickedQuit()
    {
        Application.Quit();
    }
}
