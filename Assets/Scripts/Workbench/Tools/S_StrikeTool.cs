using Unity.VisualScripting;
using UnityEngine;

public class S_StrikeTool : MonoBehaviour
{
    public void onToolClick()
    {

        S_Page page = GetComponent<S_Page>();
        page.isStrikeOn = !page.isStrikeOn;
        Debug.Log(page.isStrikeOn);
    }
}
