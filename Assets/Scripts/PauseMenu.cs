using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] CanvasGroup pauseCG;
    [SerializeField] Slider SFX_Slider, Music_Slider;
    [SerializeField] bool inMainMenu;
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
            HandlePauseMenu();
        }
    }
    public void HandlePauseMenu()
    {
        isOpen = !isOpen;
        if (isOpen) EnablePauseMenu();
        else DisablePauseMenu();
    }
    private void EnablePauseMenu()
    {
        pauseCG.alpha = 1;
        pauseCG.interactable = true;
        pauseCG.blocksRaycasts = true;
        Time.timeScale = 0;
        if (inMainMenu) return;
        Cursor.visible = true;
    }
    private void DisablePauseMenu()
    {
        pauseCG.alpha = 0;
        pauseCG.interactable = false;
        pauseCG.blocksRaycasts = false;
        Time.timeScale = 1;
        if (inMainMenu) return;
        Cursor.visible = false;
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
