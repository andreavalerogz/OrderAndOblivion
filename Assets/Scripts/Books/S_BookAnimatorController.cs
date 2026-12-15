using UnityEngine;

public class S_BookAnimatorController : MonoBehaviour
{
    private Animator anim;
    [SerializeField] private GameObject textPage1;
    //[SerializeField] private GameObject textPage2;
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void showPageText()
    {
        textPage1.SetActive(true);
        //textPage2.SetActive(true);
    }


    private void OnEnable()
    {
        anim.Rebind();
        anim.Update(0f);

        anim.ResetTrigger("open");
        anim.ResetTrigger("close");

        anim.Play("CloseBook", 0, 1f);
        anim.Update(0f);
    }
}
