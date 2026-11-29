using Unity.VisualScripting;
using UnityEngine;

public class S_WB_HUD : MonoBehaviour
{
    [SerializeField] private S_BookAnimatorController book;
    public void onPassPageClick()
    {
        Debug.Log("opening book");
        book.GetComponent<Animator>().SetTrigger("open");
        book.GetComponent<Animator>().ResetTrigger("close");
    }

    public void onBackPageClick()
    {
        book.GetComponent<Animator>().SetTrigger("close");
        book.GetComponent<Animator>().ResetTrigger("open");
    }
}
