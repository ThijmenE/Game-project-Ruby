using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class Timer : MonoBehaviour
{
    public UIDocument eventsDocument;
    private VisualElement eventshow;
    public Bedrijfsinformatie bedrijfsinformatie;
    public AIUpgrades AIUpgrades;
    [SerializeField] private float remainingTime;
    [SerializeField] private float inkomstenTime;
    [SerializeField] private float tijdTussenEvents = 15f;
    public float tijdTussenInkomst = 15f;

    private Label timerLabel;
    private Button continueButton;

    public bool isGamePaused;
    private int inkomsten;

    private void Awake()
    {
        var uiDoc = GetComponent<UIDocument>();
        var root = GetComponent<UIDocument>().rootVisualElement;
        eventshow = uiDoc.rootVisualElement.Q<VisualElement>("event-show");
        inkomstenTime = tijdTussenInkomst;

        timerLabel = uiDoc.rootVisualElement.Q<Label>("timer-label");

        if (timerLabel == null)
        {
            Debug.LogError("Label 'timer-label' niet gevonden! Controleer de naam in UI Builder.");
        }
    }

    private void Update()
    {
        if (!isGamePaused)
        {
            MainTimer();
            InkomstTimer();
            eventOnScreen();
            
            inkomsten = bedrijfsinformatie.aantalKlanten * bedrijfsinformatie.kostenKlanten - bedrijfsinformatie.aantalMedewerkers * bedrijfsinformatie.kostenMedewerkers;
            AIUpgrades.inkomstenPerDag = inkomsten;
        }
    }

    private void MainTimer()
    {
        if (remainingTime >= 0)
        {
            remainingTime -= Time.deltaTime;
        }
        else if (remainingTime <= 0)
        {
            remainingTime = 0;
            timerLabel.style.color = Color.red;
            SceneManager.LoadScene("Winscreen");
        }

        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);

        if (timerLabel != null)
            timerLabel.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private void InkomstTimer()
    {
        if (tijdTussenInkomst <= 0)
        {
            Debug.LogError("Tijd Tussen Inkomst must be greater than zero.", this);
            return;
        }

        inkomstenTime -= Time.deltaTime;
        if (inkomstenTime <= 0)
        {
            inkomstenTime = tijdTussenInkomst;

            AIUpgrades.geld += inkomsten;
            AIUpgrades.waardeBedrijf += bedrijfsinformatie.aantalKlanten * bedrijfsinformatie.kostenKlanten;
        }
    }

    private void eventOnScreen()
    {
        if (tijdTussenEvents <= 0)
        {
            Debug.LogError("Tijd Tussen Events must be greater than zero.", this);
            return;
        }

        tijdTussenEvents -= Time.deltaTime;
        if (tijdTussenEvents <= 0)
        {
            tijdTussenEvents = 15f;
            setUIVisible();
        }
    }

    public void setUIVisible()
    {
        eventsDocument.enabled = true;
        isGamePaused = true;

        continueButton = eventsDocument.rootVisualElement.Q<Button>("ContinueButton");
        if (continueButton != null)
        {
            continueButton.clicked -= ContinueGame;
            continueButton.clicked += ContinueGame;
        }
        else
        {
            Debug.LogError("Button 'ContinueButton' niet gevonden in Events UIDocument.", this);
        }
    }

    private void ContinueGame()
    {
        eventsDocument.enabled = false;
        isGamePaused = false;
    }
}