using UnityEngine;

public class S_PageAnim : MonoBehaviour
{
    private Animator anim;
    void Start()
    {
        anim = GetComponent<Animator>();   
    }

    public void enableSealAnim()
    {
        anim.SetTrigger("sealenabled");
    }
}
