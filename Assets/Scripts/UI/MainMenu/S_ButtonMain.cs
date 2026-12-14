using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class S_ButtonMain : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI button;

    private float startSize;
    private Color startColor;
    public void onHover()
    {
        startSize = button.fontSize;
        startColor = button.color;
        button.fontSize = button.fontSize * 1.1f;
        button.color = new Color32(167, 149, 108, 255);
    }

    public void onExitHover()
    {
        button.fontSize = startSize;
        button.color = startColor;
    }
}
