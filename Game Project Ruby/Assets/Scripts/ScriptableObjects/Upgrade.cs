using UnityEngine;

[CreateAssetMenu(fileName = "New Upgrade", menuName = "Upgrade")]
public class Upgrade : ScriptableObject
{
    public string naam;
    public string beschrijving;
    public int prijs;
    public bool gekocht;
}