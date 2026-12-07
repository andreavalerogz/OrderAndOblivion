using System;
using UnityEngine;

public class S_WorkBench : MonoBehaviour
{
    [SerializeField] private GameObject WB_Book;
    [SerializeField] private GameObject WB_HUD;
    [SerializeField] private GameObject Book_HUD;
    [SerializeField] private S_Page bookPage;
    private bool hasBook = false;
    S_BookInstance topBook = null;


    [SerializeField] private S_EnterWorkBench wbScript;

    private void Start()
    {
        GameManager.instance.onStateChanged += checkInspection;
        wbScript = GetComponent<S_EnterWorkBench>();
    }
    public void initializeWorkBench()
    {
        if (S_BookManager.instance.getTopBook() != null)
        {
            topBook = S_BookManager.instance.getTopBook();
            S_HUDManager.instance.showWBUI(topBook.bookData);
            WB_Book.SetActive(true);
            hasBook = true;
            WB_HUD.SetActive(true);
            Book_HUD.SetActive(false);
        }
    }

    public void closeWorkBench()
    {
        if (hasBook)
        {
            // S_HUDManager.instance.hideWBUI();
            WB_Book.SetActive(false);
            WB_HUD.SetActive(false);
            Book_HUD.SetActive(true);
            bookPage.gameObject.SetActive(false);

            if (bookPage.isBeingAltered) topBook.isModified = true;
            topBook = null;
        }
    }

    void checkInspection(OFFICE_STATE state)
    {
        if (state == OFFICE_STATE.Inspection) { 
            closeWorkBench();
            wbScript.exitCamera();
        }
    }
}
