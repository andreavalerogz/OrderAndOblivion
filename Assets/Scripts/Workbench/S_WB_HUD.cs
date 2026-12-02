using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class S_WB_HUD : MonoBehaviour
{
    [SerializeField] private S_BookAnimatorController book;
    [SerializeField] private GameObject bookInfoPanel;
    [SerializeField] private GameObject textPage1;
    [SerializeField] private GameObject textPage2;
    private Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        textPage1.SetActive(false);
        textPage2.SetActive(false);
    }
    public void onPassPageClick()
    {
        Debug.Log("opening book");
        book.GetComponent<Animator>().SetTrigger("open");
        book.GetComponent<Animator>().ResetTrigger("close");
    }

    public void onBackPageClick()
    {
        textPage1.SetActive(false);
        textPage2.SetActive(false);
        book.GetComponent<Animator>().SetTrigger("close");
        book.GetComponent<Animator>().ResetTrigger("open");
    }

    public void onInfoClick() {
        bookInfoPanel.SetActive(true);
    }

}
