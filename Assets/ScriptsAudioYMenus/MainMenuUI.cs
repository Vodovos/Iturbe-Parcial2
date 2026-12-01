using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MainMenuUI : MonoBehaviour
{
    [Header("--- Escena Jugable de esta entrega ---")]
    [SerializeField] private string gameplaySceneName = "Roguelike";

    [Header("--- Paneles ---")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("--- Navegación Gamepad ---")]
    [SerializeField] private GameObject firstMainButton;

    void Start()
    {
        Time.timeScale = 1f;
        if (mainPanel != null) mainPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        if (firstMainButton != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(firstMainButton);
    }

    public void PlayGame()
    {
        AudioManager.Instance?.PlayUIClick();
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void OpenSettings()
    {
        if (mainPanel != null) mainPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
        AudioManager.Instance?.PlayUIClick();
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (mainPanel != null) mainPanel.SetActive(true);
        if (firstMainButton != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(firstMainButton);
        AudioManager.Instance?.PlayUIClick();
    }

    public void QuitGame()
    {
        AudioManager.Instance?.PlayUIClick();
        Application.Quit();
    }
}