using UnityEngine;
using UnityEngine.UIElements;

public class AIUpgradesDisplay : MonoBehaviour
{
    public Bedrijfsinformatie bedrijfsinformatie;
    public AIUpgrades AIUpgrades;
    public VisualTreeAsset uxmlAsset;

    private Label geld;
    private Label waardeBedrijf;
    private Label inkomstenPerDag;


    void Awake()
    {
        VisualElement geldInformatie = GetComponent<UIDocument>().rootVisualElement;

        geld = geldInformatie.Q<Label>("Geld");
        waardeBedrijf = geldInformatie.Q<Label>("WaardeBedrijf");
        inkomstenPerDag = geldInformatie.Q<Label>("InkomstenPerDag");

        AIUpgrades.geld = 0;
        AIUpgrades.waardeBedrijf = 0;
        AIUpgrades.inkomstenPerDag = 0;
    }

    void Update()
    {
        geld.text = "Geld: " + AIUpgrades.geld.ToString();
        waardeBedrijf.text = "Waarde bedrijf: " + AIUpgrades.waardeBedrijf.ToString();
        inkomstenPerDag.text = "Inkomsten per dag: " + AIUpgrades.inkomstenPerDag.ToString();

        bedrijfsinformatie.aantalMedewerkers = bedrijfsinformatie.aantalKlanten / Mathf.CeilToInt(bedrijfsinformatie.klantenPerMedewerker);
    }
}