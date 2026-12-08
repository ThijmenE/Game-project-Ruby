using UnityEngine;
using UnityEngine.UIElements;

public class UpgradeDisplay : MonoBehaviour
{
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

    [Header("Huidige Selectie")]
    public Upgrade upgrade;
    public AIUpgrades AIUpgrades;

    [Header("Alle Upgrades")]
    public UpgradeKnop[] alleUpgrades;

    private void Awake()
    {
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
        if (upgradeTreeDocument == null || gameUIDocument == null)
        {
            Debug.LogError("Sleep zowel het 'Upgrade Tree' als het 'Game UI' object in de Inspector!");
            return;
        }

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
            else
            {
                Debug.LogWarning("Knop niet gevonden in Upgrade Tree: " + item.buttonNaam);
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
        if (upgradePrijs != null) upgradePrijs.text = upgrade.prijs.ToString();
    }

    public void KoopUpgrade()
    {
        if (AIUpgrades.geld >= upgrade.prijs && upgrade.gekocht == false)
        {
            AIUpgrades.geld -= upgrade.prijs;
            Debug.Log("Gekocht: " + upgrade.naam + " voor " + upgrade.prijs);
            upgrade.gekocht = true;
        }
        else if (upgrade.gekocht == true)
        {
            Debug.Log("je hebt dit al gekocht");
        }
        else if (AIUpgrades.geld <= upgrade.prijs)
        {
            int teWeinig = upgrade.prijs - AIUpgrades.geld;
            Debug.Log("kan " + upgrade.naam + " niet betalen omdat je " + teWeinig + " geld mist.");
        }

    }
}
