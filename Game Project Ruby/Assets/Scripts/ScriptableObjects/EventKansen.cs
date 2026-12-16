using UnityEngine;

[CreateAssetMenu(fileName = "EventKansen", menuName = "EventKansen")]
public class EventKansen : ScriptableObject
{
    public float kansGoedAI;
    public float kansGoedAlgemeen;
    public float kansNeutraalAI;
    public float kansNeutraalAlgemeen;
    public float kansSlechtAI;
    public float kansSlechtAlgemeen;
    public float kansGoed;
    public float kansNeutraal;
    public float kansSlecht;
    public float totaal;
}