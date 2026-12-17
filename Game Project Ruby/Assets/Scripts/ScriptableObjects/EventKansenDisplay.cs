using UnityEngine;
using UnityEngine.UIElements;

public class EventKansenDisplay : MonoBehaviour
{
    
    public EventKansen eventKansen;
    public VisualTreeAsset uxmlAsset;

    private Label kansGoedAI;
    private Label kansGoedAlgemeen;
    private Label kansNeutraalAI;
    private Label kansNeutraalAlgemeen;
    private Label kansSlechtAI;
    private Label kansSlechtAlgemeen;
    private Label kansGoed;
    private Label kansNeutraal;
    private Label kansSlecht;
    public AIUpgrades aIUpgrades;
    private Label bedrijfsWaarde;


    private void Awake()
    {
        VisualElement EventInformatie = GetComponent<UIDocument>().rootVisualElement;
        VisualElement EventStats = GetComponent<UIDocument>().rootVisualElement;
        VisualElement BedrijfsInformatie = GetComponent<UIDocument>().rootVisualElement;
        
        kansGoedAI = EventInformatie.Q<Label>("EventGoedAI");
        kansGoedAlgemeen = EventInformatie.Q<Label>("EventGoedAlgemeen");
        kansNeutraalAI= EventInformatie.Q<Label>("EventNeutraalAI");
        kansNeutraalAlgemeen = EventInformatie.Q<Label>("EventNeutraalAlgemeen");
        kansSlechtAI = EventInformatie.Q<Label>("EventSlechtAI");
        kansSlechtAlgemeen = EventInformatie.Q<Label>("EventSlechtAlgemeen");
        kansGoed = EventStats.Q<Label>("EventGoed");
        kansNeutraal = EventStats.Q<Label>("EventNeutraal");
        kansSlecht = EventStats.Q<Label>("EventSlecht");
        bedrijfsWaarde = BedrijfsInformatie.Q<Label>("WaardeBedrijf");

        eventKansen.kansGoedAI = 10f;
        eventKansen.kansGoedAlgemeen = 10f;
        eventKansen.kansNeutraalAI = 10f;
        eventKansen.kansNeutraalAlgemeen = 10f;
        eventKansen.kansSlechtAI = 10f;
        eventKansen.kansSlechtAlgemeen = 10f;
    }

    private void Update()
    {
        eventKansen.kansGoed = eventKansen.kansGoedAI + eventKansen.kansGoedAlgemeen;
        eventKansen.kansNeutraal = eventKansen.kansNeutraalAI + eventKansen.kansNeutraalAlgemeen;
        eventKansen.kansSlecht = eventKansen.kansSlechtAI + eventKansen.kansSlechtAlgemeen;

        eventKansen.totaal = eventKansen.kansGoed + eventKansen.kansNeutraal + eventKansen.kansSlecht;

        kansGoedAI.text = (eventKansen.kansGoedAI / eventKansen.totaal * 100f).ToString("F1") + "% kans voor goed AI event";
        kansGoedAlgemeen.text = (eventKansen.kansGoedAlgemeen / eventKansen.totaal * 100f).ToString("F1") + "% kans voor goed algemeen event";
        kansNeutraalAI.text = (eventKansen.kansNeutraalAI / eventKansen.totaal * 100f).ToString("F1") + "% kans voor neutraal AI event";
        kansNeutraalAlgemeen.text = (eventKansen.kansNeutraalAlgemeen / eventKansen.totaal * 100f).ToString("F1") + "% kans voor neutraal algemeen event";
        kansSlechtAI.text = (eventKansen.kansSlechtAI / eventKansen.totaal * 100f).ToString("F1") + "% kans voor slecht AI event";
        kansSlechtAlgemeen.text = (eventKansen.kansSlechtAlgemeen / eventKansen.totaal * 100f).ToString("F1") + "% kans voor slecht algemeen event";
        kansGoed.text = (eventKansen.kansGoed / eventKansen.totaal * 100f).ToString("F1") + "% kans voor goed event";
        kansNeutraal.text = (eventKansen.kansNeutraal / eventKansen.totaal * 100f).ToString("F1") + "% kans voor neutraal event";
        kansSlecht.text = (eventKansen.kansSlecht / eventKansen.totaal * 100f).ToString("F1") + "% kans voor slecht event";

        
        bedrijfsWaarde.text = "Waarde bedrijf: " + aIUpgrades.waardeBedrijf.ToString();
    }
}