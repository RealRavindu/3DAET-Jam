using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] CanvasGroup pauseCG;
    [SerializeField] Slider SFX_Slider, Music_Slider;
    private bool isOpen = false;
    private void OnEnable()
    {
        SFX_Slider.onValueChanged.AddListener(HandleSFXVolChanged);
        Music_Slider.onValueChanged.AddListener(HandleMusicVolChanged);
    }
    private void OnDisable()
    {
        SFX_Slider.onValueChanged.RemoveListener(HandleSFXVolChanged);
        SFX_Slider.onValueChanged.RemoveListener(HandleMusicVolChanged);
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
    public void HandleSFXVolChanged(float value)
    {
        Settings.HandleSFXVolumeChange(value);
    }
    public void HandleMusicVolChanged(float value)
    {
        Settings.HandleMusicVolumeChange(value);
    }
    public void ClickedQuit()
    {
        Application.Quit();
    }
}
