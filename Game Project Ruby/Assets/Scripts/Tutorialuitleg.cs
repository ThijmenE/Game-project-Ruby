using UnityEngine;
using UnityEngine.UIElements;
public class Tutorialuitleg : MonoBehaviour
{
    public UIDocument tutorialDocument;
    private Button StartButton;

    private void Awake()
    {
        tutorialUitleg();
    }

    public void tutorialUitleg()
    {
        tutorialDocument.enabled = true;
        StartButton = tutorialDocument.rootVisualElement.Q<Button>("StartButton");

        if (StartButton != null)
        {
            StartButton.clicked -= OnStartButtonClicked;
            StartButton.clicked += OnStartButtonClicked;
        }
        else
        {
            Debug.LogError("StartButton niet gevonden! Controleer de naam in UI Builder.");
        }
    }

    private void OnStartButtonClicked()
    {
        tutorialDocument.enabled = false;
    }
}
