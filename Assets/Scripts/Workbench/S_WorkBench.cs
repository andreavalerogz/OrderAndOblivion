using System;
using UnityEngine;

public class S_WorkBench : MonoBehaviour
{
    [SerializeField] private GameObject WB_Book;
    [SerializeField] private GameObject WB_HUD;
    [SerializeField] private GameObject Book_HUD;
    [SerializeField] private GameObject pagePanel;
    [SerializeField] private GameObject bookInfoPanel;
    //[SerializeField] private GameObject rulesPanel;
    [SerializeField] private S_Page bookPage;
    private bool hasBook = false;
    S_BookInstance topBook = null;

    bool wbHUDOpen = false;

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
            wbHUDOpen = true;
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
            bookPage.isSealOn = false;
            bookPage.isStrikeOn = false;

            wbHUDOpen = false;
            WB_Book.SetActive(false);
            WB_HUD.SetActive(false);
            Book_HUD.SetActive(true);

            pagePanel.SetActive(false);
            bookInfoPanel.SetActive(false);
            //rulesPanel.SetActive(false);
            topBook = null;
        }
    }

    private void Update()
    {
        if (S_PlayerInputActions.instance.inputs.WorkBench.Exit.WasPressedThisFrame())
        {
            closeWorkBench();

            if (!wbHUDOpen)
            {
                wbScript.exitCamera();
                wbScript.exit();
            }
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
