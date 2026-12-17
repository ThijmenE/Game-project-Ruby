using UnityEngine;
using UnityEngine.UIElements;

public class BedrijfsInformatieDisplay : MonoBehaviour
{
    public VisualTreeAsset uxmlAsset;

    private Label aantalKlanten;
    private Label kostenKlanten;
    private Label aantalMedewerkers;
    private Label kostenMedewerkers;
    private Label klantenPerMedewerker;
    private Label bedrijfsNaam;

    public Bedrijfsinformatie bedrijfsinformatie;

    void Awake()
    {
        VisualElement Left = GetComponent<UIDocument>().rootVisualElement;
        VisualElement BedrijfsInformatie = GetComponent<UIDocument>().rootVisualElement;
        
        aantalKlanten = Left.Q<Label>("AantalKlantenGetal");
        kostenKlanten = Left.Q<Label>("InkomstenPerKlantGetal");
        aantalMedewerkers = Left.Q<Label>("AantalMedewerkersGetal");
        kostenMedewerkers = Left.Q<Label>("KostenPerMedewerkerGetal");
        klantenPerMedewerker = Left.Q<Label>("KlantenPerMedewerkerGetal");
        bedrijfsNaam = BedrijfsInformatie.Q<Label>("BedrijfNaam");

        bedrijfsinformatie.aantalKlanten = 5;
        bedrijfsinformatie.kostenKlanten = 5;
        bedrijfsinformatie.aantalMedewerkers = 0;
        bedrijfsinformatie.kostenMedewerkers = 5;
        bedrijfsinformatie.klantenPerMedewerker = 3;

        
        bedrijfsNaam.text = bedrijfsinformatie.bedrijfsNaam;
    }

    void Update()
    {
        aantalKlanten.text = bedrijfsinformatie.aantalKlanten.ToString();
        kostenKlanten.text = bedrijfsinformatie.kostenKlanten.ToString();
        aantalMedewerkers.text = bedrijfsinformatie.aantalMedewerkers.ToString();
        kostenMedewerkers.text = bedrijfsinformatie.kostenMedewerkers.ToString();
        klantenPerMedewerker.text = bedrijfsinformatie.klantenPerMedewerker.ToString();
    }
}