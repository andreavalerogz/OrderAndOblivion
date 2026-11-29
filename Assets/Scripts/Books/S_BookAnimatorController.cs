using UnityEngine;

public class S_BookAnimatorController : MonoBehaviour
{
    private Animator anim;
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

}
