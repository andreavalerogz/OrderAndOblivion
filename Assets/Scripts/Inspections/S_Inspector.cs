using UnityEngine;

public class S_Inspector : MonoBehaviour
{
    Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void startInspection()
    {
        animator.SetTrigger("inspection");
    }

    public void endInspection()
    {
        animator.SetTrigger("end");
    }
}
