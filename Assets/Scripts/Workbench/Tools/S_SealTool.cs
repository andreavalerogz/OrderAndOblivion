using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class S_SealTool : MonoBehaviour
{
    [SerializeField] public GameObject sealButton;
    [SerializeField] public Image sealImage;


    public void onToolClick()
    {
        S_Page page = GetComponent<S_Page>();
        page.isSealOn = !page.isSealOn;

        if (page.isSealOn) sealImage.color = new Color32(223, 204, 154, 255);
        else sealImage.color = new Color32(182, 182, 182, 255);

        if (page.isStrikeOn)
        {
            page.isStrikeOn = false;
            page.streakImage.color = new Color32(211, 211, 211, 255);
        } 
    }

}
