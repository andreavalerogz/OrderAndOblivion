using UnityEngine;

public class S_PageAnim : MonoBehaviour
{
    private Animator anim;

    public void enableSealAnim()
    {
        if (anim == null) anim = GetComponent<Animator>();
        anim.SetTrigger("sealenabled");
    }
}
