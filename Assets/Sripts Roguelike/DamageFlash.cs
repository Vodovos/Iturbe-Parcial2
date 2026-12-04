using System.Collections;
using UnityEngine;

public class DamageFlash : MonoBehaviour
{
    private Renderer[] renderers;
    private Material[] materials;
    private Color[] originalColors;
    private bool[] usesBaseColor;
    private Coroutine flashRoutine;

    void Awake()
    {
        CacheMaterials();
    }

    public void CacheMaterials()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        materials = new Material[renderers.Length];
        originalColors = new Color[renderers.Length];
        usesBaseColor = new bool[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
        {
            materials[i] = renderers[i].material;
            if (materials[i].HasProperty("_BaseColor"))
            {
                usesBaseColor[i] = true;
                originalColors[i] = materials[i].GetColor("_BaseColor");
            }
            else if (materials[i].HasProperty("_Color"))
            {
                usesBaseColor[i] = false;
                originalColors[i] = materials[i].color;
            }
        }
    }

    public void TriggerFlash(int flashes = 2, float duration = 0.06f)
    {
        if (materials == null || materials.Length == 0) CacheMaterials();

        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            RestoreColors();
        }

        flashRoutine = StartCoroutine(FlashRoutine(flashes, duration));
    }

    private IEnumerator FlashRoutine(int flashes, float duration)
    {
        for (int f = 0; f < flashes; f++)
        {
            SetAllColors(Color.red);
            yield return new WaitForSeconds(duration);
            RestoreColors();
            yield return new WaitForSeconds(duration);
        }

        flashRoutine = null;
    }

    private void SetAllColors(Color color)
    {
        for (int i = 0; i < materials.Length; i++)
        {
            if (materials[i] == null) continue;
            if (usesBaseColor[i]) materials[i].SetColor("_BaseColor", color);
            else if (materials[i].HasProperty("_Color")) materials[i].color = color;
        }
    }

    private void RestoreColors()
    {
        for (int i = 0; i < materials.Length; i++)
        {
            if (materials[i] == null) continue;
            if (usesBaseColor[i]) materials[i].SetColor("_BaseColor", originalColors[i]);
            else if (materials[i].HasProperty("_Color")) materials[i].color = originalColors[i];
        }
    }

    void OnDestroy()
    {
        StopAllCoroutines();
    }
}