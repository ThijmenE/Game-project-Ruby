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

    private void Start()
    {
        var gameMenuDocument = GetComponent<UIDocument>();
        timer = GetComponent<Timer>();

        if (gameMenuDocument == null || bedrijfsinformatieDocument == null || upgradeTreeDocument == null || GameUIDocument == null || timer == null)
        {
            Debug.LogError("UISwitch heeft het Game Menu, beide UI Documents en een Timer-component nodig.", this);
            enabled = false;
            return;
        }

        var gameMenuRoot = gameMenuDocument.rootVisualElement;
        bedrijfsinformatieMenu = bedrijfsinformatieDocument.rootVisualElement;
        upgradeTree = upgradeTreeDocument.rootVisualElement;
        gameuiMenu = GameUIDocument.rootVisualElement;

        var bedrijfsinformatieButton = gameMenuRoot.Q<Button>("BedrijfsinformatieButton");
        var aiUpgradeButton = gameMenuRoot.Q<Button>("AIUpgradeButton");
        var bedrijfsinformatieAiUpgradeButton = bedrijfsinformatieMenu.Q<Button>("AIUpgrades");

        if (bedrijfsinformatieButton == null || aiUpgradeButton == null || bedrijfsinformatieAiUpgradeButton == null)
        {
            Debug.LogError("Een navigatieknop voor UISwitch is niet gevonden in de UXML-bestanden.", this);
            enabled = false;
            return;
        }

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
    
        timer.isGamePaused = false;
    }
}
