using UnityEngine;

public class S_BookAnimatorController : MonoBehaviour
{
    private Animator anim;
    [SerializeField] private GameObject textPage1;
    [SerializeField] private GameObject textPage2;
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void showPageText()
    {
        textPage1.SetActive(true);
        textPage2.SetActive(true);
    }


}
