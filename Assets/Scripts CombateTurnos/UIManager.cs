using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Paneles Principales")]
    public GameObject battleMenuPanel;
    public GameObject hudCombateContainer;
    public GameObject victoryPanel;
    public GameObject defeatPanel;

    [Header("Navegación Gamepad / Teclado")]
    public GameObject firstBattleButton;
    public GameObject firstVictoryButton;
    public GameObject firstDefeatButton;

    [Header("Elementos de Combate")]
    public Slider playerHealthSlider;
    public Slider enemyHealthSlider;
    public TMP_Text turnIndicatorText;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (battleMenuPanel != null) battleMenuPanel.SetActive(false);
        if (hudCombateContainer != null) hudCombateContainer.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (defeatPanel != null) defeatPanel.SetActive(false);
    }

    public void ShowBattleUI(bool show)
    {
        if (battleMenuPanel != null) battleMenuPanel.SetActive(show);
        if (hudCombateContainer != null) hudCombateContainer.SetActive(show);

        if (show && firstBattleButton != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstBattleButton);
        }
    }

    public void UpdateHealthBars(int playerHP, int playerMaxHP, int enemyHP, int enemyMaxHP)
    {
        if (playerHealthSlider != null)
            playerHealthSlider.value = (float)playerHP / playerMaxHP;

        if (enemyHealthSlider != null)
            enemyHealthSlider.value = (float)enemyHP / enemyMaxHP;
    }

    public void SetTurnIndicator(string message)
    {
        if (turnIndicatorText != null)
            turnIndicatorText.text = message;
    }

    public void ShowVictoryScreen()
    {
        if (victoryPanel != null) victoryPanel.SetActive(true);
        AudioManager.Instance?.PlayVictory();

        if (firstVictoryButton != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstVictoryButton);
        }
    }

    public void ShowDefeatScreen()
    {
        if (defeatPanel != null) defeatPanel.SetActive(true);
        AudioManager.Instance?.PlayPlayerDied();

        if (firstDefeatButton != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstDefeatButton);
        }
    }
}