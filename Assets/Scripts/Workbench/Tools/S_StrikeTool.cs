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

        if (page.isStrikeOn) strikeButton.color = new Color32(217, 174, 116, 255);
        else strikeButton.color = new Color32(211, 211, 211, 255);

        if (page.isSealOn)
        {
            page.isSealOn = false;
            page.sealImage.color = new Color32(182, 182, 182, 255);
        }
    }
}
