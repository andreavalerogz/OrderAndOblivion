using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class S_ButtonSettings : MonoBehaviour
{
    TextMeshProUGUI text;
    private Color color;
    private float size;
    private void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        color = text.color;
        size = text.fontSize;
    }
    public void onHover()
    {
        text.fontSize = text.fontSize * 1.2f;
        text.color = new Color32(157, 136, 68, 255);
    }

    public void onExitHover()
    {
        text.fontSize = size;
        text.color = color;
    }
}
