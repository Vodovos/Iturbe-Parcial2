using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBarUI : MonoBehaviour
{
    [Header("Posición en Canvas (Esquina Superior Izquierda)")]
    [SerializeField] private Vector2 anchoredPosition = new Vector2(30f, -30f);
    [SerializeField] private Vector2 barSize = new Vector2(300f, 30f);

    private RectTransform rootRect;
    private Image fillImage;
    private Image ghostFillImage;
    private Image borderImage;
    private TMP_Text hpText;

    private float targetFill = 1f;
    private float currentFill = 1f;
    private float ghostFill = 1f;
    private bool isInitialized = false;
    private Coroutine shakeRoutine;

    private readonly Color healthyColor = new Color(0.18f, 0.80f, 0.35f, 1f);
    private readonly Color warningColor = new Color(0.95f, 0.72f, 0.12f, 1f);
    private readonly Color dangerColor = new Color(0.90f, 0.20f, 0.22f, 1f);

    void Awake()
    {
        BuildUI();
    }

    void OnEnable()
    {
        PlayerController.OnHealthChanged += HandleHealthChanged;
    }

    void OnDisable()
    {
        PlayerController.OnHealthChanged -= HandleHealthChanged;
    }

    private void BuildUI()
    {
        GameObject rootObj = new GameObject("PlayerHealthBar_Root", typeof(RectTransform), typeof(Image));
        rootObj.transform.SetParent(transform, false);

        rootRect = rootObj.GetComponent<RectTransform>();
        rootRect.anchorMin = new Vector2(0f, 1f);
        rootRect.anchorMax = new Vector2(0f, 1f);
        rootRect.pivot = new Vector2(0f, 1f);
        rootRect.anchoredPosition = anchoredPosition;
        rootRect.sizeDelta = barSize;

        borderImage = rootObj.GetComponent<Image>();
        borderImage.color = new Color(0.08f, 0.08f, 0.12f, 0.92f);

        // Fondo oscuro interior
        GameObject bgObj = new GameObject("Background", typeof(RectTransform), typeof(Image));
        bgObj.transform.SetParent(rootObj.transform, false);
        RectTransform bgRect = bgObj.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = new Vector2(4f, 4f);
        bgRect.offsetMax = new Vector2(-4f, -4f);
        bgObj.GetComponent<Image>().color = new Color(0.16f, 0.16f, 0.20f, 1f);

        // Barra fantasma (daño reciente)
        GameObject ghostObj = new GameObject("GhostFill", typeof(RectTransform), typeof(Image));
        ghostObj.transform.SetParent(bgObj.transform, false);
        RectTransform ghostRect = ghostObj.GetComponent<RectTransform>();
        ghostRect.anchorMin = Vector2.zero;
        ghostRect.anchorMax = Vector2.one;
        ghostRect.offsetMin = Vector2.zero;
        ghostRect.offsetMax = Vector2.zero;

        ghostFillImage = ghostObj.GetComponent<Image>();
        ghostFillImage.color = new Color(1f, 0.92f, 0.55f, 0.95f);
        ghostFillImage.type = Image.Type.Filled;
        ghostFillImage.fillMethod = Image.FillMethod.Horizontal;
        ghostFillImage.fillOrigin = (int)Image.OriginHorizontal.Left;

        // Barra principal
        GameObject fillObj = new GameObject("HealthFill", typeof(RectTransform), typeof(Image));
        fillObj.transform.SetParent(bgObj.transform, false);
        RectTransform fillRect = fillObj.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        fillImage = fillObj.GetComponent<Image>();
        fillImage.color = healthyColor;
        fillImage.type = Image.Type.Filled;
        fillImage.fillMethod = Image.FillMethod.Horizontal;
        fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;

        // Texto numérico centrado (Ej: 100 / 100)
        GameObject textObj = new GameObject("HPText", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObj.transform.SetParent(rootObj.transform, false);
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        hpText = textObj.GetComponent<TextMeshProUGUI>();
        hpText.fontSize = 18f;
        hpText.fontStyle = FontStyles.Bold;
        hpText.color = Color.white;
        hpText.alignment = TextAlignmentOptions.Center;
        hpText.outlineWidth = 0.22f;
        hpText.outlineColor = Color.black;
    }

    private void HandleHealthChanged(float current, float max)
    {
        float newRatio = max > 0f ? Mathf.Clamp01(current / max) : 0f;
        bool tookDamage = isInitialized && newRatio < targetFill;

        targetFill = newRatio;
        if (hpText != null)
        {
            hpText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
        }

        if (!isInitialized)
        {
            currentFill = targetFill;
            ghostFill = targetFill;
            isInitialized = true;
            ApplyVisuals();
        }
        else if (tookDamage)
        {
            if (shakeRoutine != null) StopCoroutine(shakeRoutine);
            shakeRoutine = StartCoroutine(DamageShakeRoutine());
        }
    }

    void Update()
    {
        currentFill = Mathf.MoveTowards(currentFill, targetFill, Time.unscaledDeltaTime * 3f);

        if (ghostFill > currentFill)
            ghostFill = Mathf.MoveTowards(ghostFill, currentFill, Time.unscaledDeltaTime * 0.8f);
        else
            ghostFill = currentFill;

        ApplyVisuals();
    }

    private void ApplyVisuals()
    {
        if (fillImage != null)
        {
            fillImage.fillAmount = currentFill;
            if (currentFill > 0.5f) fillImage.color = healthyColor;
            else if (currentFill > 0.25f) fillImage.color = warningColor;
            else fillImage.color = dangerColor;
        }

        if (ghostFillImage != null)
        {
            ghostFillImage.fillAmount = ghostFill;
        }
    }

    private IEnumerator DamageShakeRoutine()
    {
        if (borderImage != null) borderImage.color = Color.red;

        float duration = 0.25f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float damper = 1f - (elapsed / duration);
            float offsetX = Mathf.Sin(elapsed * 70f) * 8f * damper;
            rootRect.anchoredPosition = anchoredPosition + new Vector2(offsetX, 0f);
            yield return null;
        }

        rootRect.anchoredPosition = anchoredPosition;
        if (borderImage != null) borderImage.color = new Color(0.08f, 0.08f, 0.12f, 0.92f);
    }
}