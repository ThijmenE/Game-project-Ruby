using UnityEngine;
using UnityEngine.UIElements;

public class Winscreen : MonoBehaviour
{
    public AIUpgrades aIUpgrades;
    public UIDocument winUIDocument;
    private Label winData;


    void Awake()
    {
        VisualElement Wrapper = GetComponent<UIDocument>().rootVisualElement;

        winData = Wrapper.Q<Label>("EindScore");
    }

    void Start()
    {
        winData.text = aIUpgrades.waardeBedrijf.ToString();
    }
}