using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CarSelectorUI : MonoBehaviour
{
    [Header("Perfiles Disponibles (ScriptableObjects)")]
    [SerializeField] private CarConfigSO[] availableConfigs;
    [SerializeField] private CarController carController;
    [SerializeField] private RaceHUDAndCountdown hudAndCountdown;

    private GameObject selectorCanvasObj;

    private void Awake()
    {
        if (carController == null) carController = FindFirstObjectByType<CarController>();
        if (hudAndCountdown == null) hudAndCountdown = FindFirstObjectByType<RaceHUDAndCountdown>();
    }

    private void Start()
    {
        if (availableConfigs != null && availableConfigs.Length > 0)
        {
            // Bloquear auto, RaceManager y cuenta atrás hasta que el jugador elija
            if (carController != null) carController.enabled = false;
            if (RaceManager.Instance != null) RaceManager.Instance.enabled = false;

            Time.timeScale = 0f;
            BuildSelectorUI();
        }
        else if (hudAndCountdown != null)
        {
            hudAndCountdown.StartCountdown();
        }
    }

    private void BuildSelectorUI()
    {
        selectorCanvasObj = new GameObject("CarSelector_Canvas");
        Canvas canvas = selectorCanvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = selectorCanvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        selectorCanvasObj.AddComponent<GraphicRaycaster>();

        // Fondo oscuro semitransparente
        GameObject bgObj = new GameObject("Backdrop", typeof(RectTransform));
        bgObj.transform.SetParent(selectorCanvasObj.transform, false);
        RectTransform bgRect = bgObj.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;
        Image bgImg = bgObj.AddComponent<Image>();
        bgImg.color = new Color(0.05f, 0.06f, 0.09f, 0.92f);

        // Título
        GameObject titleObj = new GameObject("Title", typeof(RectTransform));
        titleObj.transform.SetParent(bgObj.transform, false);
        RectTransform titleRect = titleObj.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.80f);
        titleRect.anchorMax = new Vector2(0.5f, 0.80f);
        titleRect.sizeDelta = new Vector2(1100f, 90f);
        TextMeshProUGUI titleTMP = titleObj.AddComponent<TextMeshProUGUI>();
        titleTMP.text = "SELECCIONÁ LA CONFIGURACIÓN DEL VEHÍCULO";
        titleTMP.fontSize = 36f;
        titleTMP.fontStyle = FontStyles.Bold;
        titleTMP.alignment = TextAlignmentOptions.Center;
        titleTMP.color = Color.white;

        // Contenedor horizontal de tarjetas
        GameObject rowObj = new GameObject("CardsRow", typeof(RectTransform));
        rowObj.transform.SetParent(bgObj.transform, false);
        RectTransform rowRect = rowObj.GetComponent<RectTransform>();
        rowRect.anchorMin = new Vector2(0.5f, 0.44f);
        rowRect.anchorMax = new Vector2(0.5f, 0.44f);
        rowRect.sizeDelta = new Vector2(1260f, 360f);

        HorizontalLayoutGroup layout = rowObj.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 35f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;

        foreach (CarConfigSO config in availableConfigs)
        {
            if (config == null) continue;
            CreateConfigCard(rowObj.transform, config);
        }
    }

    private void CreateConfigCard(Transform parent, CarConfigSO config)
    {
        GameObject cardObj = new GameObject($"Card_{config.configName}", typeof(RectTransform));
        cardObj.transform.SetParent(parent, false);

        Image cardBg = cardObj.AddComponent<Image>();
        cardBg.color = new Color(0.12f, 0.14f, 0.19f, 0.98f);

        Outline outline = cardObj.AddComponent<Outline>();
        outline.effectColor = new Color(0.25f, 0.75f, 1f, 0.6f);
        outline.effectDistance = new Vector2(2f, -2f);

        Button btn = cardObj.AddComponent<Button>();
        ColorBlock colors = btn.colors;
        colors.normalColor = new Color(0.12f, 0.14f, 0.19f, 1f);
        colors.highlightedColor = new Color(0.20f, 0.28f, 0.40f, 1f);
        colors.pressedColor = new Color(0.10f, 0.45f, 0.65f, 1f);
        btn.colors = colors;

        btn.onClick.AddListener(() => SelectConfig(config));

        GameObject txtObj = new GameObject("InfoText", typeof(RectTransform));
        txtObj.transform.SetParent(cardObj.transform, false);
        RectTransform txtRect = txtObj.GetComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.offsetMin = new Vector2(24f, 22f);
        txtRect.offsetMax = new Vector2(-24f, -22f);

        TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
        tmp.alignment = TextAlignmentOptions.TopLeft;
        tmp.fontSize = 20f;
        tmp.color = Color.white;
        tmp.text =
            $"<b><size=28><color=#4CC9F0>{config.configName.ToUpper()}</color></size></b>\n\n" +
            $"<color=#CBD5E1>{config.description}</color>\n\n" +
            $"• Velocidad Máx: <b>{config.maxSpeed}</b>\n" +
            $"• Aceleración: <b>{config.accelerationForce}</b>\n" +
            $"• Maniobrabilidad: <b>{config.turnSpeed}</b>\n" +
            $"• Integridad (HP): <b>{config.maxHealth}</b>";
    }

    private void SelectConfig(CarConfigSO chosen)
    {
        if (carController != null)
        {
            carController.ApplyConfig(chosen);
        }

        // Dejamos RaceManager pausado hasta que salga "GO!"
        Time.timeScale = 1f;
        Destroy(selectorCanvasObj);

        if (hudAndCountdown != null)
        {
            hudAndCountdown.StartCountdown();
        }
        else
        {
            if (RaceManager.Instance != null) RaceManager.Instance.enabled = true;
            if (carController != null) carController.enabled = true;
        }
    }
}