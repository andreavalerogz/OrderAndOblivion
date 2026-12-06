using UnityEngine;

public class S_SealTool : MonoBehaviour
{
    public void onToolClick()
    {
        S_Page page = GetComponent<S_Page>();
        page.isSealOn = !page.isSealOn;
    }
}
