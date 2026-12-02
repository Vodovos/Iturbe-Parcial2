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

    [Header("Barra de Integridad Elegante")]
    public Image healthFillImage;
    public Image delayedFillImage;
    public TMP_Text healthText;
    public Gradient healthColorGradient; // Opcional: verde -> amarillo -> rojo
    public float fillSmoothSpeed = 10f;
    public float delayedBarSpeed = 2.5f;

    [Header("Paneles Finales")]
    public GameObject victoryPanel;
    public TMP_Text victoryTimeText;
    public GameObject defeatPanel;
    public TMP_Text defeatReasonText;

    [Header("Referencia al Auto")]
    public CarController playerCar;

    private float targetFillAmount = 1f;

    void Awake()
    {
        Instance = this;
        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (defeatPanel != null) defeatPanel.SetActive(false);
        if (warningText != null) warningText.gameObject.SetActive(false);

        // Si no configurás el gradiente a mano en el Inspector, creamos uno por defecto
        if (healthColorGradient == null || healthColorGradient.colorKeys.Length == 0)
        {
            healthColorGradient = new Gradient();
            healthColorGradient.SetKeys(
                new GradientColorKey[]
                {
                    new GradientColorKey(new Color(0.9f, 0.2f, 0.2f), 0.2f),
                    new GradientColorKey(new Color(0.95f, 0.75f, 0.15f), 0.55f),
                    new GradientColorKey(new Color(0.18f, 0.8f, 0.44f), 1.0f)
                },
                new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) }
            );
        }
    }

    void Start()
    {
        if (playerCar != null)
        {
            UpdateHealth(playerCar.currentHealth, playerCar.maxHealth);
            if (healthFillImage != null) healthFillImage.fillAmount = 1f;
            if (delayedFillImage != null) delayedFillImage.fillAmount = 1f;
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

        AnimateHealthBars();
    }

    void AnimateHealthBars()
    {
        if (healthFillImage != null)
        {
            healthFillImage.fillAmount = Mathf.Lerp(healthFillImage.fillAmount, targetFillAmount, Time.deltaTime * fillSmoothSpeed);
            healthFillImage.color = healthColorGradient.Evaluate(healthFillImage.fillAmount);
        }

        if (delayedFillImage != null)
        {
            if (delayedFillImage.fillAmount > targetFillAmount)
            {
                delayedFillImage.fillAmount = Mathf.MoveTowards(delayedFillImage.fillAmount, targetFillAmount, Time.deltaTime * delayedBarSpeed * 0.4f);
            }
            else
            {
                delayedFillImage.fillAmount = targetFillAmount;
            }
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
        targetFillAmount = max > 0 ? Mathf.Clamp01((float)current / max) : 0f;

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