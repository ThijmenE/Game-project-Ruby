using UnityEngine;

public class Berekeningen : MonoBehaviour
{
    public AIUpgrades AIUpgrades;
    public Bedrijfsinformatie bedrijfsinformatie;
    public Upgrade upgrade;

    public void InkomstenPerDag()
    {
        int inkomsten = bedrijfsinformatie.aantalKlanten * bedrijfsinformatie.kostenKlanten;
        AIUpgrades.inkomstenPerDag = inkomsten;
        AIUpgrades.geld += inkomsten;
    }
}