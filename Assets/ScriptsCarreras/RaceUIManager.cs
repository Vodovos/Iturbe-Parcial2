using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RaceUIManager : MonoBehaviour
{
    public static RaceUIManager Instance;

    [Header("HUD en Carrera")]
    public TMP_Text timerText;
    public TMP_Text checkpointText;
    public TMP_Text speedText;
    public TMP_Text warningText;
    public Slider healthBar;
    public TMP_Text healthText;

    [Header("Paneles Finales")]
    public GameObject victoryPanel;
    public TMP_Text victoryTimeText;
    public GameObject defeatPanel;
    public TMP_Text defeatReasonText;

    [Header("Referencia al Auto")]
    public CarController playerCar;

    void Awake()
    {
        Instance = this;
        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (defeatPanel != null) defeatPanel.SetActive(false);
        if (warningText != null) warningText.gameObject.SetActive(false);
    }

    void Start()
    {
        if (playerCar != null)
        {
            UpdateHealth(playerCar.currentHealth, playerCar.maxHealth);
        }
        if (RaceManager.Instance != null)
        {
            UpdateCheckpoints(0, RaceManager.Instance.totalCheckpoints);
        }
    }

    void Update()
    {
        if (playerCar != null && speedText != null)
        {
            speedText.text = $"{Mathf.RoundToInt(playerCar.GetCurrentSpeedKmh())} KM/H";
        }
    }

    public void UpdateTimer(float timeRemaining)
    {
        if (timerText == null) return;
        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        int centiseconds = Mathf.FloorToInt((timeRemaining * 100f) % 100f);
        timerText.text = $"{minutes:00}:{seconds:00}.{centiseconds:00}";

        if (timeRemaining <= 15f) timerText.color = Color.red;
    }

    public void UpdateHealth(int current, int max)
    {
        if (healthBar != null)
        {
            healthBar.maxValue = max;
            healthBar.value = current;
        }
        if (healthText != null)
        {
            healthText.text = $"Integridad: {current}/{max}";
        }
    }

    public void UpdateCheckpoints(int current, int total)
    {
        if (checkpointText != null)
        {
            checkpointText.text = $"Checkpoints: {current}/{total}";
        }
    }

    public void ShowWarning(string message)
    {
        if (warningText == null) return;
        StopAllCoroutines();
        StartCoroutine(WarningRoutine(message));
    }

    IEnumerator WarningRoutine(string msg)
    {
        warningText.text = msg;
        warningText.gameObject.SetActive(true);
        yield return new WaitForSeconds(2f);
        warningText.gameObject.SetActive(false);
    }

    public void ShowVictory(float elapsedTime)
    {
        if (victoryPanel != null) victoryPanel.SetActive(true);
        if (victoryTimeText != null)
        {
            int minutes = Mathf.FloorToInt(elapsedTime / 60f);
            int seconds = Mathf.FloorToInt(elapsedTime % 60f);
            int centiseconds = Mathf.FloorToInt((elapsedTime * 100f) % 100f);
            victoryTimeText.text = $"Tiempo: {minutes:00}:{seconds:00}.{centiseconds:00}";
        }
        UnlockCursor();
    }

    public void ShowDefeat(string reason)
    {
        if (defeatPanel != null) defeatPanel.SetActive(true);
        if (defeatReasonText != null) defeatReasonText.text = reason;
        UnlockCursor();
    }

    void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}