using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class S_StrikeTool : MonoBehaviour
{
    [SerializeField] private Image strikeButton;
    public void onToolClick()
    {
        S_Page page = GetComponent<S_Page>();
        page.isStrikeOn = !page.isStrikeOn;
        Debug.Log(page.isStrikeOn);

        if (page.isStrikeOn) strikeButton.color = new Color32(119, 119, 119, 255); 
        else strikeButton.color = new Color32(62, 62, 63, 255);
    }
}
