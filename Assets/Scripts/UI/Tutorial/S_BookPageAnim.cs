using UnityEngine;

public class S_BookPageAnim : MonoBehaviour
{
    Animator anim;

    private void OnEnable()
    {
        anim = GetComponent<Animator>();

        if (!GameManager.instance.isTutorial);

        anim.SetTrigger("shine");

    }
}
