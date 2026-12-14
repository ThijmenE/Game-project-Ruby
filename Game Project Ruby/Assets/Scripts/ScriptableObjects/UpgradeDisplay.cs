using System;
using UnityEngine;
using UnityEngine.UIElements;

public class UpgradeDisplay : MonoBehaviour
{
    public event Action<Upgrade> UpgradePurchased;

    [System.Serializable]
    public struct UpgradeKnop
    {
        public string buttonNaam;
        public Upgrade upgradeData;
    }

    [Header("De twee UI Documents")]
    public UIDocument upgradeTreeDocument;
    public UIDocument gameUIDocument;

    private VisualElement upgradeMenu;
    private Label upgradeNaam;
    private Label upgradeBeschrijving;
    private Label upgradePrijs;
    private Button koopKnop;
    private KoopCheck koopCheck;

    [Header("Huidige Selectie")]
    public Upgrade upgrade;
    public AIUpgrades AIUpgrades;

    [Header("Alle Upgrades")]
    public UpgradeKnop[] alleUpgrades;

    private void Awake()
    {
        koopCheck = GetComponent<KoopCheck>();

        foreach (UpgradeKnop item in alleUpgrades)
        {
            if (item.upgradeData != null)
            {
                item.upgradeData.gekocht = false;
            }
        }
    }

    private void Start()
    {
        VisualElement treeRoot = upgradeTreeDocument.rootVisualElement;
        VisualElement gameUIRoot = gameUIDocument.rootVisualElement;

        upgradeMenu = gameUIRoot.Q<VisualElement>("UpgradeMenu");
        upgradeNaam = gameUIRoot.Q<Label>("SelectedItem");
        upgradeBeschrijving = gameUIRoot.Q<Label>("UpgradeDescription");
        upgradePrijs = gameUIRoot.Q<Label>("UpgradeCost");
        koopKnop = gameUIRoot.Q<Button>("UpgradeButton");

        if (koopKnop != null)
        {
            koopKnop.clicked += KoopUpgrade;
        }

        foreach (UpgradeKnop item in alleUpgrades)
        {
            if (string.IsNullOrEmpty(item.buttonNaam)) continue;

            Button pathKnop = treeRoot.Q<Button>(item.buttonNaam);
            if (pathKnop != null)
            {
                Upgrade gekozenData = item.upgradeData;
                pathKnop.clicked += () => OpenUpgrade(gekozenData);
            }
        }
    }

    public void OpenUpgrade(Upgrade gekozenUpgrade)
    {
        if (gekozenUpgrade == null) return;

        upgrade = gekozenUpgrade;

        if (upgradeMenu != null)
            upgradeMenu.style.display = DisplayStyle.Flex;

        if (upgradeNaam != null) upgradeNaam.text = upgrade.naam;
        if (upgradeBeschrijving != null) upgradeBeschrijving.text = upgrade.beschrijving;
        UpdateUpgradePrijs();
    }

    public void KoopUpgrade()
    {
        if (upgrade == null)
            return;

        if (koopCheck != null && !koopCheck.CanBuyUpgrade(upgrade))
            return;

        if (AIUpgrades.geld >= upgrade.prijs && upgrade.gekocht == false)
        {
            AIUpgrades.geld -= upgrade.prijs;
            upgrade.gekocht = true;
            UpdateUpgradePrijs();
            UpgradePurchased?.Invoke(upgrade);
        }
        else if (upgrade.gekocht == true)
        {
            UpdateUpgradePrijs();
        }
        else
        {
            int teWeinig = upgrade.prijs - AIUpgrades.geld;
            upgradePrijs.text = $"je mist nog {teWeinig}";
        }
    }

    private void UpdateUpgradePrijs()
    {
        if (upgradePrijs == null || upgrade == null)
            return;

        if (upgrade.gekocht)
        {
            upgradePrijs.text = "gekocht";
        }
        else
        {
            upgradePrijs.text = upgrade.prijs.ToString();
        }
    }
}