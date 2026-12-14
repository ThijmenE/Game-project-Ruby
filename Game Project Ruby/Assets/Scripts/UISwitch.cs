using UnityEngine;
using UnityEngine.UIElements;

public class UISwitch : MonoBehaviour
{
    [SerializeField] private UIDocument bedrijfsinformatieDocument;
    [SerializeField] private UIDocument upgradeTreeDocument;
    [SerializeField] private UIDocument GameUIDocument;

    private VisualElement upgradeTree;
    private VisualElement bedrijfsinformatieMenu;
    private VisualElement gameuiMenu;
    private Timer timer;
    public Upgrade start;

    private void Start()
    {
        var gameMenuDocument = GetComponent<UIDocument>();
        timer = GetComponent<Timer>();

        var gameMenuRoot = gameMenuDocument.rootVisualElement;
        bedrijfsinformatieMenu = bedrijfsinformatieDocument.rootVisualElement;
        upgradeTree = upgradeTreeDocument.rootVisualElement;
        gameuiMenu = GameUIDocument.rootVisualElement;

        var bedrijfsinformatieButton = gameMenuRoot.Q<Button>("BedrijfsinformatieButton");
        var aiUpgradeButton = gameMenuRoot.Q<Button>("AIUpgradeButton");
        var bedrijfsinformatieAiUpgradeButton = bedrijfsinformatieMenu.Q<Button>("AIUpgrades");
        
        upgradeTree.style.display = DisplayStyle.Flex;
        bedrijfsinformatieMenu.style.display = DisplayStyle.None;

        bedrijfsinformatieButton.clicked += OpenBedrijfsinformatieMenu;
        aiUpgradeButton.clicked += OpenAIUpgradeMenu;
        bedrijfsinformatieAiUpgradeButton.clicked += OpenAIUpgradeMenu;
    }

    private void OpenBedrijfsinformatieMenu()
    {
        upgradeTree.style.display = DisplayStyle.None;
        bedrijfsinformatieMenu.style.display = DisplayStyle.Flex;
        gameuiMenu.style.display = DisplayStyle.None;

        timer.isGamePaused = true;
    }

    private void OpenAIUpgradeMenu()
    {
        bedrijfsinformatieMenu.style.display = DisplayStyle.None;
        upgradeTree.style.display = DisplayStyle.Flex;
        gameuiMenu.style.display = DisplayStyle.Flex;

        if (start.gekocht == true)
        {
            timer.isGamePaused = false;
        }
    }
}