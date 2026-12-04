using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CombatHealthBarUI : MonoBehaviour
{
    private RectTransform rootRect;
    private Image fillImage;
    private Image ghostFillImage;
    private Image borderImage;
    private TMP_Text nameText;
    private TMP_Text hpValueText;

    private float targetFill = 1f;
    private float currentFill = 1f;
    private float ghostFill = 1f;
    private Vector2 baseAnchoredPos;
    private Coroutine hitEffectRoutine;

    private readonly Color healthyColor = new Color(0.18f, 0.80f, 0.35f, 1f);
    private readonly Color warningColor = new Color(0.95f, 0.72f, 0.12f, 1f);
    private readonly Color dangerColor = new Color(0.90f, 0.20f, 0.22f, 1f);

    public static CombatHealthBarUI Create(Transform parent, string title, bool alignRight)
    {
        GameObject rootObj = new GameObject($"HealthBar_{title}", typeof(RectTransform));
        rootObj.transform.SetParent(parent, false);

        CombatHealthBarUI bar = rootObj.AddComponent<CombatHealthBarUI>();
        bar.BuildUI(title, alignRight);
        return bar;
    }

    void BuildUI(string title, bool alignRight)
    {
        rootRect = GetComponent<RectTransform>();
        float width = 340f;
        float height = 34f;

        if (alignRight)
        {
            rootRect.anchorMin = new Vector2(1f, 1f);
            rootRect.anchorMax = new Vector2(1f, 1f);
            rootRect.pivot = new Vector2(1f, 1f);
            rootRect.anchoredPosition = new Vector2(-45f, -55f);
        }
        else
        {
            rootRect.anchorMin = new Vector2(0f, 1f);
            rootRect.anchorMax = new Vector2(0f, 1f);
            rootRect.pivot = new Vector2(0f, 1f);
            rootRect.anchoredPosition = new Vector2(45f, -55f);
        }

        rootRect.sizeDelta = new Vector2(width, height);
        baseAnchoredPos = rootRect.anchoredPosition;

        // 1. Borde exterior oscuro
        borderImage = gameObject.AddComponent<Image>();
        borderImage.color = new Color(0.08f, 0.08f, 0.12f, 0.92f);

        // 2. Fondo interior vacío
        GameObject bgObj = new GameObject("Background", typeof(RectTransform), typeof(Image));
        bgObj.transform.SetParent(transform, false);
        RectTransform bgRect = bgObj.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = new Vector2(4f, 4f);
        bgRect.offsetMax = new Vector2(-4f, -4f);
        bgObj.GetComponent<Image>().color = new Color(0.16f, 0.16f, 0.20f, 1f);

        // 3. Barra fantasma (muestra el daño reciente bajando con retraso)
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
        ghostFillImage.fillOrigin = alignRight ? (int)Image.OriginHorizontal.Right : (int)Image.OriginHorizontal.Left;

        // 4. Barra de vida principal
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
        fillImage.fillOrigin = alignRight ? (int)Image.OriginHorizontal.Right : (int)Image.OriginHorizontal.Left;

        // 5. Nombre del combatiente arriba de la barra
        GameObject nameObj = new GameObject("NameLabel", typeof(RectTransform), typeof(TextMeshProUGUI));
        nameObj.transform.SetParent(transform, false);
        RectTransform nameRect = nameObj.GetComponent<RectTransform>();
        nameRect.anchorMin = new Vector2(0f, 1f);
        nameRect.anchorMax = new Vector2(1f, 1f);
        nameRect.pivot = new Vector2(0.5f, 0f);
        nameRect.anchoredPosition = new Vector2(0f, 4f);
        nameRect.sizeDelta = new Vector2(0f, 28f);

        nameText = nameObj.GetComponent<TextMeshProUGUI>();
        nameText.text = title;
        nameText.fontSize = 22f;
        nameText.fontStyle = FontStyles.Bold;
        nameText.color = Color.white;
        nameText.alignment = alignRight ? TextAlignmentOptions.Right : TextAlignmentOptions.Left;
        nameText.outlineWidth = 0.22f;
        nameText.outlineColor = Color.black;

        // 6. Valor numérico centrado dentro de la barra (Ej: 100 / 100)
        GameObject valObj = new GameObject("HPText", typeof(RectTransform), typeof(TextMeshProUGUI));
        valObj.transform.SetParent(transform, false);
        RectTransform valRect = valObj.GetComponent<RectTransform>();
        valRect.anchorMin = Vector2.zero;
        valRect.anchorMax = Vector2.one;
        valRect.offsetMin = Vector2.zero;
        valRect.offsetMax = Vector2.zero;

        hpValueText = valObj.GetComponent<TextMeshProUGUI>();
        hpValueText.fontSize = 19f;
        hpValueText.fontStyle = FontStyles.Bold;
        hpValueText.color = Color.white;
        hpValueText.alignment = TextAlignmentOptions.Center;
        hpValueText.outlineWidth = 0.2f;
        hpValueText.outlineColor = Color.black;
    }

    public void SetHP(int current, int max, bool instant = false)
    {
        current = Mathf.Clamp(current, 0, max);
        float newRatio = max > 0 ? (float)current / max : 0f;
        bool tookDamage = !instant && newRatio < targetFill;

        targetFill = newRatio;
        if (hpValueText != null)
            hpValueText.text = $"{current} / {max}";

        if (instant)
        {
            currentFill = targetFill;
            ghostFill = targetFill;
            ApplyFillVisuals();
        }
        else if (tookDamage)
        {
            if (hitEffectRoutine != null) StopCoroutine(hitEffectRoutine);
            hitEffectRoutine = StartCoroutine(DamageFeedbackRoutine());
        }
    }

    void Update()
    {
        // Suavizado rápido de la barra principal
        currentFill = Mathf.MoveTowards(currentFill, targetFill, Time.deltaTime * 2.8f);

        // La barra fantasma espera un instante y cae más lento para marcar el daño sufrido
        if (ghostFill > currentFill)
        {
            ghostFill = Mathf.MoveTowards(ghostFill, currentFill, Time.deltaTime * 0.75f);
        }
        else
        {
            ghostFill = currentFill;
        }

        ApplyFillVisuals();
    }

    void ApplyFillVisuals()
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

    IEnumerator DamageFeedbackRoutine()
    {
        // Destello blanco en el borde + sacudida horizontal
        if (borderImage != null) borderImage.color = Color.white;

        float duration = 0.28f;
        float elapsed = 0f;
        float magnitude = 10f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float damper = 1f - (elapsed / duration);
            float offsetX = Mathf.Sin(elapsed * 65f) * magnitude * damper;
            rootRect.anchoredPosition = baseAnchoredPos + new Vector2(offsetX, 0f);
            yield return null;
        }

        rootRect.anchoredPosition = baseAnchoredPos;
        if (borderImage != null) borderImage.color = new Color(0.08f, 0.08f, 0.12f, 0.92f);
    }
}