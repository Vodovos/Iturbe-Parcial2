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

    private CombatHealthBarUI playerCodeBar;
    private CombatHealthBarUI enemyCodeBar;
    private bool isFirstCombatSync = true;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Ocultar los Sliders viejos si estaban en escena
        if (playerHealthSlider != null) playerHealthSlider.gameObject.SetActive(false);
        if (enemyHealthSlider != null) enemyHealthSlider.gameObject.SetActive(false);

        // Generar las barras de vida por código con feedback visual
        if (hudCombateContainer != null)
        {
            playerCodeBar = CombatHealthBarUI.Create(hudCombateContainer.transform, "Mago", false);
            enemyCodeBar = CombatHealthBarUI.Create(hudCombateContainer.transform, "Alien", true);
        }

        if (battleMenuPanel != null) battleMenuPanel.SetActive(false);
        if (hudCombateContainer != null) hudCombateContainer.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (defeatPanel != null) defeatPanel.SetActive(false);
    }

    public void ShowBattleUI(bool show)
    {
        if (battleMenuPanel != null) battleMenuPanel.SetActive(show);
        if (hudCombateContainer != null) hudCombateContainer.SetActive(show);

        if (show)
        {
            isFirstCombatSync = true;
            if (firstBattleButton != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(firstBattleButton);
            }
        }
    }

    public void UpdateHealthBars(int playerHP, int playerMaxHP, int enemyHP, int enemyMaxHP)
    {
        if (playerCodeBar != null)
            playerCodeBar.SetHP(playerHP, playerMaxHP, isFirstCombatSync);

        if (enemyCodeBar != null)
            enemyCodeBar.SetHP(enemyHP, enemyMaxHP, isFirstCombatSync);

        isFirstCombatSync = false;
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