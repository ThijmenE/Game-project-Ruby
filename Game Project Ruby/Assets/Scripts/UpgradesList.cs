using UnityEngine;
using UnityEngine.UIElements;

public class UpgradesList : MonoBehaviour
{
    [SerializeField] private UIDocument bedrijfsinformatieDocument;
    [SerializeField] private UIDocument upgradeTreeDocument;
    [SerializeField] private UIDocument GameUIDocument;
    private Timer timer;

    private void Awake()
    {
        GetComponent<UpgradeDisplay>().UpgradePurchased += OnUpgradePurchased;
    }

    private void Start()
    {
        timer = GetComponent<Timer>();
    }

    private void OnUpgradePurchased(Upgrade purchasedUpgrade)
    {
        if (purchasedUpgrade == true)
        {
            Debug.Log(purchasedUpgrade);
        }

        if (purchasedUpgrade == true)
        {
            timer.isGamePaused = false;
        }
    }
}