using Unity.Android.Gradle.Manifest;
using UnityEngine;
using UnityEngine.UIElements;

public class AIUpgradesDisplay : MonoBehaviour
{
    public VisualTreeAsset uxmlAsset;

    private Label geld;
    private Label waardeBedrijf;
    private Label inkomstenPerDag;

    public AIUpgrades AIUpgrades;

    void Awake()
    {
        VisualElement geldInformatie = GetComponent<UIDocument>().rootVisualElement;

        geld = geldInformatie.Q<Label>("Geld");
        waardeBedrijf = geldInformatie.Q<Label>("WaardeBedrijf");
        inkomstenPerDag = geldInformatie.Q<Label>("InkomstenPerDag");
    }

    void Update()
    {
        geld.text = "Geld: " + AIUpgrades.geld.ToString();
        waardeBedrijf.text = "Waarde bedrijf: " + AIUpgrades.waardeBedrijf.ToString();
        inkomstenPerDag.text = "Inkomsten per dag: " + AIUpgrades.inkomstenPerDag.ToString();
    }
}