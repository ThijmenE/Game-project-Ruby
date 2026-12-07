using UnityEngine;
using UnityEngine.UIElements;

public class UpgradeDisplay : MonoBehaviour
{
    public VisualTreeAsset uxmlAsset;

    private Label upgradeNaam;
    private Label upgradeBeschrijving;
    private Label upgradePrijs;

    public Upgrade upgrade;

    void Awake()
    {
        VisualElement UpgradeContainer = GetComponent<UIDocument>().rootVisualElement;
        
        upgradeNaam = UpgradeContainer.Q<Label>("SelectedItem");
        upgradeBeschrijving = UpgradeContainer.Q<Label>("UpgradeDescription");
        upgradePrijs = UpgradeContainer.Q<Label>("UpgradeCost");
    }

    void Update()
    {
        upgradeNaam.text = upgrade.naam;
        upgradeBeschrijving.text = upgrade.beschrijving;
        upgradePrijs.text = upgrade.prijs.ToString();
    }
}