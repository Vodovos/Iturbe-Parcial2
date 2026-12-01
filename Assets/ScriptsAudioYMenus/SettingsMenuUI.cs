using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SettingsMenuUI : MonoBehaviour
{
    [Header("--- Sliders de Volumen ---")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("--- Pantalla ---")]
    [SerializeField] private Toggle fullscreenToggle;

    [Header("--- Navegación Gamepad ---")]
    [SerializeField] private GameObject firstSelectedElement;

    void OnEnable()
    {
        if (masterSlider != null)
        {
            masterSlider.value = PlayerPrefs.GetFloat("Vol_Master", 0.8f);
            masterSlider.onValueChanged.AddListener(OnMasterChanged);
        }
        if (musicSlider != null)
        {
            musicSlider.value = PlayerPrefs.GetFloat("Vol_Music", 0.7f);
            musicSlider.onValueChanged.AddListener(OnMusicChanged);
        }
        if (sfxSlider != null)
        {
            sfxSlider.value = PlayerPrefs.GetFloat("Vol_SFX", 0.8f);
            sfxSlider.onValueChanged.AddListener(OnSFXChanged);
        }
        if (fullscreenToggle != null)
        {
            fullscreenToggle.isOn = Screen.fullScreen;
            fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
        }

        if (firstSelectedElement != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(firstSelectedElement);
        }
    }

    void OnDisable()
    {
        if (masterSlider != null) masterSlider.onValueChanged.RemoveListener(OnMasterChanged);
        if (musicSlider != null) musicSlider.onValueChanged.RemoveListener(OnMusicChanged);
        if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(OnSFXChanged);
        if (fullscreenToggle != null) fullscreenToggle.onValueChanged.RemoveListener(OnFullscreenChanged);
        PlayerPrefs.Save();
    }

    private void OnMasterChanged(float val) => AudioManager.Instance?.SetMasterVolume(val);
    private void OnMusicChanged(float val) => AudioManager.Instance?.SetMusicVolume(val);
    private void OnSFXChanged(float val) => AudioManager.Instance?.SetSFXVolume(val);

    private void OnFullscreenChanged(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        AudioManager.Instance?.PlayUIClick();
    }
}