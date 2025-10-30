using UnityEngine;
using TMPro;

public class DiceUI : MonoBehaviour
{
    public TextMeshProUGUI valueText;
    public void SetValue(int value)
    {
        valueText.text = value.ToString();
    }
}
