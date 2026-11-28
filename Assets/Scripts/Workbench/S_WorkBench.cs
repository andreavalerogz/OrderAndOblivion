using System;
using UnityEngine;

public class S_WorkBench : MonoBehaviour
{

    public void initializeWorkBench()
    {
        S_BookInstance topBook = S_BookManager.instance.getTopBook();
        S_HUDManager.instance.showWBUI(topBook.bookData);
    }

    public void closeWorkBench()
    {
        S_HUDManager.instance.hideWBUI();
    }
}
