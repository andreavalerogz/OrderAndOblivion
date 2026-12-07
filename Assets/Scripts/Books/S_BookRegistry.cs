using System.Collections.Generic;
using UnityEngine;

// BOOK REGISTRY: SAVES AND LOADS THE DECISIONS THE USER MADE W THE BOOKS
public class S_BookRegistry : MonoBehaviour
{
    public static S_BookRegistry instance;

    // book registry dictornaty (we save the id and the BookDecision made)
    private Dictionary<int, D_BookDecision> bookDecisions = new Dictionary<int, D_BookDecision>();


    // SINGLETON
    private void Awake()
    {
        if (instance != null && instance != this) // destroy if we already have one
        {
            Destroy(gameObject);
            return;
        }
        instance = this; // instance and dont destroy just in case
    }

    public void setBooksDecision(int bookID, BOOK_STATE status)
    {
        D_BookDecision bookDecisionAuxiliar;
        if (!bookAlreadyExists(bookID))
        {
            bookDecisionAuxiliar = new D_BookDecision(bookID, status, GameManager.instance.day);
            bookDecisions.Add(bookID, bookDecisionAuxiliar);
        }
        else
        {
            bookDecisionAuxiliar = getBookDecision(bookID);
            bookDecisionAuxiliar.setBookDecision(status, GameManager.instance.day);
        }

        switch(status)
        {
            case BOOK_STATE.Burned:
                GameManager.instance.suspicionValue -= 3f;
                GameManager.instance.rebellionValue -= 5.5f;
                break;
            case BOOK_STATE.None:
                break;
            case BOOK_STATE.Hidden:
                GameManager.instance.suspicionValue += 5f;
                GameManager.instance.rebellionValue += 3f;
                break;
            case BOOK_STATE.Modified:
                GameManager.instance.suspicionValue -= 1f;
                GameManager.instance.rebellionValue -= 1f;
                break;
        }

        Debug.Log(" State - " + bookDecisionAuxiliar.getBookState() + " Day - " + bookDecisionAuxiliar.getBookDecisionDate());
        if (GameManager.instance.dayHasToEnd())
        {
            GameManager.instance.finishDay(); 
        }

        Debug.Log("Day has to end? " + GameManager.instance.dayHasToEnd());
    }

    // GETTERS
    bool bookAlreadyExists(int ID)
    {
        foreach(int bookID in bookDecisions.Keys)
        {
            if (bookID == ID) return true;
        }
        return false;
    }
    public D_BookDecision getBookDecision(int ID)
    {
        foreach (int bookID in bookDecisions.Keys)
        {
            if (bookID == ID) return bookDecisions[ID];
        }
        return null;
    }

    public int[] getBookValues()
    {
        int booksModified = 0;
        int booksHidden = 0;
        int booksBurned = 0;

        foreach (SO_Book book in GameManager.instance.currentWorkDay.booksInWorkDay)
        {
            int bookID = book.ID;
            D_BookDecision bookDecision = getBookDecision(bookID);
            switch(bookDecision.getBookState())
            {
                case BOOK_STATE.Modified:
                    booksModified++;
                    break;
                case BOOK_STATE.Hidden:
                    booksHidden++;
                    break;
                case BOOK_STATE.Burned:
                    booksBurned++;
                    break;
            }
        }
        int[] bookValues = new int[3] { booksModified, booksHidden, booksBurned };
        return bookValues;
    }
    // DEBUG
    /*
    public void DebugBookRegistry()
    {
        foreach (var book in bookDecisions)
        {
            D_BookDecision bookDecisionAuxiliar = bookDecisions[book.Key];
           
        }
    }
    */

}
