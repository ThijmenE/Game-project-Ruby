using UnityEngine;
using UnityEngine.UIElements;

public class KoopCheck : MonoBehaviour
{

    public AIUpgrades AIUpgrades;
    private Label kanNietKopen;

    [System.Serializable]
    public struct UpgradeArray
    {
        public Upgrades[] Upgrades;
    }

    [System.Serializable]
    public struct Upgrades
    {
        public Upgrade upgrade;
    }

    [System.Serializable]
    public struct SplitUpgrades
    {
        public Upgrade upgrade1;
        public Upgrade upgrade2;
    }

    public UpgradeArray[] pathUpgrades;
    public SplitUpgrades[] uniqueUpgrades;

    void Awake()
    {
        VisualElement UpgradeMenu = GetComponent<UIDocument>().rootVisualElement;

        kanNietKopen = UpgradeMenu.Q<Label>("UpgradeCost");
    }

    public bool CanBuyUpgrade(Upgrade upgrade)
    {
        for (int pathIndex = 0; pathIndex < pathUpgrades.Length; pathIndex++)
        {
            UpgradeArray path = pathUpgrades[pathIndex];
            if (path.Upgrades == null)
                continue;

            for (int upgradeIndex = 1; upgradeIndex < path.Upgrades.Length; upgradeIndex++)
            {
                if (path.Upgrades[upgradeIndex].upgrade != upgrade)
                    continue;

                Upgrade previousUpgrade = path.Upgrades[upgradeIndex - 1].upgrade;
                if (previousUpgrade != null && previousUpgrade.gekocht)
                    return true;

                kanNietKopen.text = $"{upgrade.naam} kan niet gekocht worden. Koop het vorige item in het pad eerst";
                return false;
            }
        }
        return true;
    }
}