using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RaceHUDAndCountdown : MonoBehaviour
{
    [Header("Referencias del Auto")]
    [SerializeField] private CarController carController;

    [Header("Configuración Cuenta Atrás")]
    [SerializeField] private bool playCountdownOnStart = true;
    [SerializeField] private float stepDuration = 0.85f;
    [SerializeField] private float startScale = 2.6f;
    [SerializeField] private float endScale = 0.75f;

    // Elementos UI creados por código
    private Canvas hudCanvas;
    private Image healthFillImage;
    private Image healthGhostImage;
    private Image healthFlashImage;
    private TextMeshProUGUI healthText;
    private TextMeshProUGUI countdownText;

    private float displayedHealth;
    private float ghostHealth;
    private float lastKnownHealth;
    private float damageFlashTimer;
    private bool raceStarted;

    // Propiedad pública por si RaceManager quiere consultar si ya arrancó
    public bool RaceStarted => raceStarted;

    private void Awake()
    {
        if (carController == null)
        {
            carController = FindFirstObjectByType<CarController>();
        }

        BuildUI();
    }

    private void Start()
    {
        if (carController != null)
        {
            float current = carController.CurrentHealth > 0 ? carController.CurrentHealth : carController.MaxHealth;
            displayedHealth = current;
            ghostHealth = current;
            lastKnownHealth = current;
        }

        if (playCountdownOnStart)
        {
            StartCoroutine(CountdownRoutine());
        }
        else
        {
            raceStarted = true;
            countdownText.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        UpdateHealthBar();
    }

    private void BuildUI()
    {
        // 1. Buscar o crear Canvas propio de alta resolución
        GameObject canvasObj = new GameObject("RaceProceduralHUD_Canvas");
        hudCanvas = canvasObj.AddComponent<Canvas>();
        hudCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        hudCanvas.sortingOrder = 50;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // 2. Contenedor de Barra de Vida (Arriba a la izquierda)
        GameObject panelObj = CreateUIObject("HealthBar_Container", canvasObj.transform);
        RectTransform panelRect = panelObj.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0f, 1f);
        panelRect.anchorMax = new Vector2(0f, 1f);
        panelRect.pivot = new Vector2(0f, 1f);
        panelRect.anchoredPosition = new Vector2(40f, -35f);
        panelRect.sizeDelta = new Vector2(420f, 68f);

        Image panelBg = panelObj.AddComponent<Image>();
        panelBg.color = new Color(0.08f, 0.09f, 0.12f, 0.88f);

        Outline panelOutline = panelObj.AddComponent<Outline>();
        panelOutline.effectColor = new Color(1f, 1f, 1f, 0.22f);
        panelOutline.effectDistance = new Vector2(2f, -2f);

        // Etiqueta superior "INTEGRIDAD DEL VEHÍCULO"
        GameObject labelObj = CreateUIObject("Health_Label", panelObj.transform);
        RectTransform labelRect = labelObj.GetComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0f, 1f);
        labelRect.anchorMax = new Vector2(1f, 1f);
        labelRect.pivot = new Vector2(0.5f, 1f);
        labelRect.anchoredPosition = new Vector2(0f, -6f);
        labelRect.sizeDelta = new Vector2(-24f, 22f);

        TextMeshProUGUI labelTMP = labelObj.AddComponent<TextMeshProUGUI>();
        labelTMP.text = "INTEGRIDAD DEL VEHÍCULO";
        labelTMP.fontSize = 15f;
        labelTMP.fontStyle = FontStyles.Bold;
        labelTMP.color = new Color(0.75f, 0.80f, 0.88f, 1f);
        labelTMP.alignment = TextAlignmentOptions.Left;

        // Pista interior oscura de la barra
        GameObject trackObj = CreateUIObject("Health_Track", panelObj.transform);
        RectTransform trackRect = trackObj.GetComponent<RectTransform>();
        trackRect.anchorMin = new Vector2(0f, 0f);
        trackRect.anchorMax = new Vector2(1f, 0f);
        trackRect.pivot = new Vector2(0.5f, 0f);
        trackRect.anchoredPosition = new Vector2(0f, 10f);
        trackRect.sizeDelta = new Vector2(-24f, 28f);

        Image trackBg = trackObj.AddComponent<Image>();
        trackBg.color = new Color(0.03f, 0.04f, 0.05f, 0.95f);

        // Barra fantasma (rastro amarillo/naranja al recibir daño)
        GameObject ghostObj = CreateUIObject("Health_Ghost", trackObj.transform);
        StretchFull(ghostObj.GetComponent<RectTransform>());
        healthGhostImage = ghostObj.AddComponent<Image>();
        healthGhostImage.sprite = CreateSolidSprite();
        healthGhostImage.type = Image.Type.Filled;
        healthGhostImage.fillMethod = Image.FillMethod.Horizontal;
        healthGhostImage.fillOrigin = (int)Image.OriginHorizontal.Left;
        healthGhostImage.color = new Color(1f, 0.65f, 0.15f, 0.85f);

        // Barra principal de vida
        GameObject fillObj = CreateUIObject("Health_Fill", trackObj.transform);
        StretchFull(fillObj.GetComponent<RectTransform>());
        healthFillImage = fillObj.AddComponent<Image>();
        healthFillImage.sprite = CreateSolidSprite();
        healthFillImage.type = Image.Type.Filled;
        healthFillImage.fillMethod = Image.FillMethod.Horizontal;
        healthFillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
        healthFillImage.color = new Color(0.18f, 0.85f, 0.42f, 1f);

        // Brillo superior sutil estilo glass/arcade
        GameObject glossObj = CreateUIObject("Health_Gloss", trackObj.transform);
        RectTransform glossRect = glossObj.GetComponent<RectTransform>();
        glossRect.anchorMin = new Vector2(0f, 0.52f);
        glossRect.anchorMax = new Vector2(1f, 1f);
        glossRect.offsetMin = Vector2.zero;
        glossRect.offsetMax = Vector2.zero;
        Image glossImg = glossObj.AddComponent<Image>();
        glossImg.color = new Color(1f, 1f, 1f, 0.14f);

        // Flash de impacto sobre la barra
        GameObject flashObj = CreateUIObject("Health_DamageFlash", trackObj.transform);
        StretchFull(flashObj.GetComponent<RectTransform>());
        healthFlashImage = flashObj.AddComponent<Image>();
        healthFlashImage.color = new Color(1f, 0.2f, 0.2f, 0f);

        // Texto numérico centrado (ej: "100 / 100")
        GameObject numObj = CreateUIObject("Health_ValueText", trackObj.transform);
        StretchFull(numObj.GetComponent<RectTransform>());
        healthText = numObj.AddComponent<TextMeshProUGUI>();
        healthText.fontSize = 18f;
        healthText.fontStyle = FontStyles.Bold;
        healthText.color = Color.white;
        healthText.alignment = TextAlignmentOptions.Center;
        healthText.outlineWidth = 0.22f;
        healthText.outlineColor = new Color(0f, 0f, 0f, 0.85f);

        // 3. Texto central para la cuenta atrás "3, 2, 1, GO!"
        GameObject cdObj = CreateUIObject("Countdown_Text", canvasObj.transform);
        RectTransform cdRect = cdObj.GetComponent<RectTransform>();
        cdRect.anchorMin = new Vector2(0.5f, 0.5f);
        cdRect.anchorMax = new Vector2(0.5f, 0.5f);
        cdRect.pivot = new Vector2(0.5f, 0.5f);
        cdRect.anchoredPosition = new Vector2(0f, 60f);
        cdRect.sizeDelta = new Vector2(700f, 260f);

        countdownText = cdObj.AddComponent<TextMeshProUGUI>();
        countdownText.fontSize = 150f;
        countdownText.fontStyle = FontStyles.Bold | FontStyles.Italic;
        countdownText.alignment = TextAlignmentOptions.Center;
        countdownText.outlineWidth = 0.25f;
        countdownText.outlineColor = new Color(0.05f, 0.05f, 0.08f, 0.95f);
    }

    private void UpdateHealthBar()
    {
        if (carController == null) return;

        float maxHp = Mathf.Max(1f, carController.MaxHealth);
        float currentHp = Mathf.Clamp(carController.CurrentHealth, 0f, maxHp);

        // Detectar golpe nuevo para disparar flash rojo
        if (currentHp < lastKnownHealth - 0.01f)
        {
            damageFlashTimer = 0.25f;
        }
        lastKnownHealth = currentHp;

        // Suavizado de barra principal y barra fantasma
        displayedHealth = Mathf.Lerp(displayedHealth, currentHp, Time.deltaTime * 16f);
        if (ghostHealth > displayedHealth)
        {
            ghostHealth = Mathf.MoveTowards(ghostHealth, displayedHealth, maxHp * 0.45f * Time.deltaTime);
        }
        else
        {
            ghostHealth = displayedHealth;
        }

        float ratio = displayedHealth / maxHp;
        healthFillImage.fillAmount = ratio;
        healthGhostImage.fillAmount = ghostHealth / maxHp;

        // Gradiente dinámico de color según porcentaje de vida
        Color healthyColor = new Color(0.16f, 0.86f, 0.42f); // Verde esmeralda
        Color warningColor = new Color(0.98f, 0.78f, 0.14f); // Amarillo ámbar
        Color dangerColor = new Color(0.92f, 0.20f, 0.22f); // Rojo alerta

        if (ratio > 0.5f)
            healthFillImage.color = Color.Lerp(warningColor, healthyColor, (ratio - 0.5f) * 2f);
        else
            healthFillImage.color = Color.Lerp(dangerColor, warningColor, ratio * 2f);

        // Flash al recibir daño
        if (damageFlashTimer > 0f)
        {
            damageFlashTimer -= Time.deltaTime;
            float alpha = Mathf.Clamp01(damageFlashTimer / 0.25f) * 0.65f;
            healthFlashImage.color = new Color(1f, 0.25f, 0.25f, alpha);
        }
        else
        {
            healthFlashImage.color = new Color(1f, 0.25f, 0.25f, 0f);
        }

        healthText.text = $"{Mathf.CeilToInt(currentHp)} / {Mathf.CeilToInt(maxHp)}";
    }

    private IEnumerator CountdownRoutine()
    {
        raceStarted = false;

        // Bloquear control del auto durante el 3, 2, 1
        if (carController != null)
        {
            carController.enabled = false;
        }

        string[] steps = { "3", "2", "1", "GO!" };
        Color[] stepColors =
        {
            new Color(1f, 0.30f, 0.25f), // 3 - Rojo
            new Color(1f, 0.68f, 0.15f), // 2 - Naranja
            new Color(1f, 0.92f, 0.22f), // 1 - Amarillo
            new Color(0.20f, 0.95f, 0.45f) // GO! - Verde brillante
        };

        countdownText.gameObject.SetActive(true);

        for (int i = 0; i < steps.Length; i++)
        {
            bool isGo = (i == steps.Length - 1);
            countdownText.text = steps[i];
            Color baseColor = stepColors[i];

            // Apenas aparece "GO!", habilitamos el auto para que pueda acelerar en el acto
            if (isGo)
            {
                raceStarted = true;
                if (carController != null)
                {
                    carController.enabled = true;
                }
            }

            float duration = isGo ? stepDuration * 0.85f : stepDuration;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                // Curva suave: arranca grande y se achica hacia el centro
                float eased = 1f - Mathf.Pow(1f - t, 2.2f);
                float currentScale = isGo
                    ? Mathf.Lerp(1.8f, 1.0f, eased)
                    : Mathf.Lerp(startScale, endScale, eased);

                countdownText.transform.localScale = Vector3.one * currentScale;

                // Fade out en el último 30% de cada número
                float alpha = t < 0.7f ? 1f : Mathf.Lerp(1f, 0f, (t - 0.7f) / 0.3f);
                countdownText.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);

                yield return null;
            }
        }

        countdownText.gameObject.SetActive(false);
    }

    private GameObject CreateUIObject(string name, Transform parent)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        return obj;
    }

    private void StretchFull(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private Sprite CreateSolidSprite()
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
    }
}