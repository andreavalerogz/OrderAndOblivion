using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

// MANAGES ALL THE INFORMAPTION OF THE PLAYERS BOOKS (SINGLETON)
public class S_BookManager : MonoBehaviour
{
    public static S_BookManager instance;

    public Stack<S_BookInstance> booksInHand = new Stack<S_BookInstance>();
    public SO_Book topBookData;

    // EVENTS
    public event Action<SO_Book> onBookChanged; // EVENT if we change the book in hand!

    // OUTLINE TUTO
    private S_BookInstance outlinedBook;
    string outlinedTarget;
    public S_CabinetManager cabinetManager;

    private void Awake()
    {
        if (instance != null && instance != this) // destroy if we already have one
        {
            Destroy(gameObject);
            return;
        }
        instance = this; // instance and dont destroy just in case

        // getBooks();
    }

    public void UpdateTopBook()
    {
        // if he has a book -> we save it
        // if he does not -> we save it as null
        S_BookInstance top = booksInHand.Count > 0 ? booksInHand.Peek() : null;
        topBookData = top != null ? top.bookData : null;
        if (topBookData != null) S_HUDManager.instance.showMessage("Press Q to DROP book");

        onBookChanged(topBookData); // we call the event and we send the bookdata (if theres something subscribed to it)
        updateOutlineTutorial(top);

        // guarrada historica
        bool showCabinets = GameManager.instance.day == 2 && topBookData != null && topBookData.ID == 3;
        if (!showCabinets && !GameManager.instance.isTutorial) cabinetManager.disOutlineCabinets();

    }

    public S_BookInstance getTopBook()
    {
        if (booksInHand.Count != 0) return booksInHand.Peek();
        return null;
    }

    public void removeTopBook()
    {
        booksInHand.Pop();
        UpdateTopBook();
    }

    public void updateOutlineTutorial(S_BookInstance top)
    {
        S_BookInstance wantToOutline = GameManager.instance.isTutorial ? top : null;

        string wantTarget = null;
        if (wantToOutline != null)
            wantTarget = wantToOutline.isModified ? wantToOutline.bookData.tutorialOutlineOB : "workbench";

        if (outlinedBook != null && outlinedTarget != wantTarget)
            S_Tutorial.instance.OutlineObject(outlinedBook, outlinedTarget, false);

        if (wantToOutline != null)
            S_Tutorial.instance.OutlineObject(wantToOutline, wantTarget, true);

        outlinedBook = wantToOutline;
        outlinedTarget = wantTarget;

        Debug.Log("BOOK NEX TARGET: " + wantTarget);
    }
}
