using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UpgradeSelectionUI : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private UpgradeCardUI[] cardSlots = new UpgradeCardUI[3];

    private GameRoundManager roundManager;

    void Awake()
    {
        roundManager = FindFirstObjectByType<GameRoundManager>();
        Close();
    }

    public void Open(List<UpgradeData> randomUpgrades)
    {
        panelRoot.SetActive(true);

        Button firstActiveButton = null;

        for (int i = 0; i < cardSlots.Length; i++)
        {
            if (i < randomUpgrades.Count && randomUpgrades[i] != null)
            {
                cardSlots[i].gameObject.SetActive(true);
                cardSlots[i].Setup(randomUpgrades[i], OnUpgradeChosen);

                if (firstActiveButton == null)
                    firstActiveButton = cardSlots[i].GetComponentInChildren<Button>();
            }
            else
            {
                cardSlots[i].gameObject.SetActive(false);
            }
        }

        if (firstActiveButton != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(firstActiveButton.gameObject);
        }
    }

    private void OnUpgradeChosen(UpgradeData chosen)
    {
        AudioManager.Instance?.PlayUIClick();
        Close();
        roundManager.ApplySelectedUpgrade(chosen);
    }

    public void Close()
    {
        panelRoot.SetActive(false);
    }
}