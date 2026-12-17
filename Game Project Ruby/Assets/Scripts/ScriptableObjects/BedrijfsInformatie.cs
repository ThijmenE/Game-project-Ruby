using UnityEngine;

[CreateAssetMenu(fileName = "Waardes", menuName = "Bedrijfsinformatie")]
public class Bedrijfsinformatie : ScriptableObject
{
    public string bedrijfsNaam;
    public int aantalKlanten;
    public int kostenKlanten;
    public int aantalMedewerkers;
    public int kostenMedewerkers;
    public int klantenPerMedewerker;
}