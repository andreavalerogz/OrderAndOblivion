using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class S_SealTool : MonoBehaviour
{
    [SerializeField] public GameObject sealButton;

    public void onToolClick()
    {
        S_Page page = GetComponent<S_Page>();
        page.isSealOn = !page.isSealOn;

         if (page.isSealOn) sealButton.GetComponent<Image>().color = new Color32(141, 42, 42, 255);
        else sealButton.GetComponent<Image>().color = new Color32(82, 37, 37, 255);
    }
}
