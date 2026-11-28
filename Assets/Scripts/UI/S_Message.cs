using TMPro;
using UnityEngine;

public class S_Message : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI messageText;

    public void setText(string text)
    {
        messageText.text = text;
    }
}
