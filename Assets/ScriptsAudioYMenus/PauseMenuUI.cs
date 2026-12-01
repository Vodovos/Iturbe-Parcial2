using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class PauseMenuUI : MonoBehaviour
{
    [Header("--- Paneles ---")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("--- Navegación Gamepad ---")]
    [SerializeField] private GameObject firstPauseButton;

    [Header("--- Escena de Menú Principal de esta entrega ---")]
    [SerializeField] private string mainMenuSceneName = "MainMenu_Roguelike";

    private bool isPaused;

    void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    void Update()
    {
        bool pausePressed = false;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            pausePressed = true;

        if (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame)
            pausePressed = true;

        if (pausePressed)
        {
            // Evita abrir pausa si el juego ya está frenado por muerte o selección de mejoras
            if (!isPaused && Time.timeScale == 0f) return;

            if (isPaused) Resume();
            else Pause();
        }
    }

    public void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        if (firstPauseButton != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(firstPauseButton);
    }

    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        AudioManager.Instance?.PlayUIClick();
    }

    public void OpenSettings()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
        AudioManager.Instance?.PlayUIClick();
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(true);
        if (firstPauseButton != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(firstPauseButton);
        AudioManager.Instance?.PlayUIClick();
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PlayUIClick();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.PlayUIClick();
        SceneManager.LoadScene(mainMenuSceneName);
    }
}