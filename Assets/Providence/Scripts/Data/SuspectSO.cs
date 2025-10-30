using UnityEngine;

[CreateAssetMenu(menuName = "Providence/Suspect")]
public class SuspectSO : ScriptableObject
{
    public string suspectId; //идентификатор персонажа
    public string displayName; //имя персонажа          
    public int diceCount = 3; //количество кубиков

    
    public DiceType[] possibleTypes; //возможные типы кубиков
    public float[] typeWeights; // веса типов кубиков

    
    [Range(0,1)] public float fearBias = 0.5f;    // 0..1
    [Range(0,1)] public float angerBias = 0.5f;
    [Range(0,1)] public float doubtBias = 0.5f;
    [Range(0,1)] public float euphoriaBias = 0.5f;
}
