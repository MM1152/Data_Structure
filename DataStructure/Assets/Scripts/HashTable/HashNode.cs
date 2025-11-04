using TMPro;
using UnityEngine;

public class HashNode : MonoBehaviour
{
    public TextMeshProUGUI text;

    public void UpdateText(string msg)
    {
        text.text = msg;
    }
}
