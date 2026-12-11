using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Splines;

public class S_BookSlot : MonoBehaviour, I_Interact, I_Highlight
{
    [SerializeField] Transform anchor; // where the middle of book should be (just in case)
    public S_BookInstance currentBook { get; private set; } // book in the slot
    public bool isFree => currentBook == null; // if its free or not (default depends on the current book) 

    // PLACE BOOK
    [SerializeField] private Vector3 bookPlacedSize = new Vector3(3f, 3f, 3f);
    [SerializeField] private Transform inFrontAnchor;
    [SerializeField] private float transitionTime = .3f;
    private Vector3 bookOriginalSize;
    private Vector3 bookSize;
    Vector3 oldBookPosition;
    Quaternion oldBookRotation;
    Coroutine placeAnim;

    [SerializeField] private GameObject bookSlotGhost;

    // BOOK SHELF
    [SerializeField] private GameObject bShelfParent;
    public void setBShelf(GameObject bshelf)
    {
        bShelfParent = bshelf;
    }

    // AUDIO
    [SerializeField] private AudioClip insertbook;

    // function to try to place it
    public bool tryToPlace(S_BookInstance book, string parentTag)
    {
        if (!isFree) return false; // if it isnt free returns false

        if(parentTag == "Archive" && bShelfParent.GetComponent<S_BookShelf>().bShelfGenre != book.bookData.genre) return false;
        // if it is free, we save the book in currentBook and we place it in the anchor (and we parent the book to it) returns true
        currentBook = book;
        placeAnim = StartCoroutine(PlaceBook(book));
        return true;
    }

    // function to take off a book (it returns the book so we can get it in hand again)
    /*
    public S_BookInstance takeBookOff()
    {
        var bookTaken = currentBook;
        currentBook = null;
        bookTaken.transform.localScale = bookOriginalSize;
        return bookTaken;
    }
    */

    public void Interact(GameObject player)
    {
        S_PickDrop PickDropSC = player.GetComponent<S_PickDrop>();

        if (isFree)
        {
            string parentTag = getParentTag();
            S_BookInstance topBook = S_BookManager.instance.getTopBook();
            if (topBook != null)
            {
                if (topBook.isModified && parentTag == "Hidden") return;
                if (!topBook.isModified && parentTag == "Archive") return;
                bool isBookPlaced = tryToPlace(topBook, parentTag);
                if (isBookPlaced)
                {
                    Debug.Log("placing book");
                    setHighlight(false);
                    S_BookManager.instance.removeTopBook();

                    if (GameManager.instance.isTutorial)
                    {
                        Debug.Log("aaaaaaaaaa");
                        S_Tutorial.instance.OutlineObject(topBook, topBook.bookData.tutorialOutlineOB, false);
                    }

                    switch (parentTag)
                    {
                        case "Hidden":
                            S_BookRegistry.instance.setBooksDecision(topBook.bookData.ID, BOOK_STATE.Hidden);
                            break;
                        case "Archive":
                            S_BookRegistry.instance.setBooksDecision(topBook.bookData.ID, BOOK_STATE.Modified);
                            break;
                        case null:
                            S_BookRegistry.instance.setBooksDecision(topBook.bookData.ID, BOOK_STATE.None);
                            break;
                        default:
                            S_BookRegistry.instance.setBooksDecision(topBook.bookData.ID, BOOK_STATE.Modified);
                            break;
                    }
                }
            }
        }
        else
        {
            // PickDropSC.PickUpBook(takeBookOff());
        }
    }

    string getParentTag () { return transform.parent.tag; }

    IEnumerator PlaceBook(S_BookInstance book)
    {
        bookOriginalSize = book.transform.localScale;
        book.transform.SetParent(anchor, true);
        Vector3 frontPoint = anchor.InverseTransformPoint(inFrontAnchor.position);
        yield return MoveBook(book, frontPoint, Quaternion.identity, bookPlacedSize, transitionTime);
        if(S_AudioManager.instance != null) S_AudioManager.instance.playAudioSound(insertbook, .1f);
        yield return MoveBook(book, Vector3.zero, Quaternion.identity, bookPlacedSize, transitionTime);

    }

    IEnumerator MoveBook(S_BookInstance book, Vector3 newPosition, Quaternion newRotation, Vector3 newScale, float transitionDuration)
    {
        // read values and save them
        bookSize = book.transform.localScale;
        oldBookPosition = book.transform.localPosition;
        oldBookRotation = book.transform.localRotation;

        // loop
        for (float i = 0; i < transitionDuration; i += Time.deltaTime)
        {
            float k = i / transitionDuration;
            book.transform.localPosition = Vector3.Lerp(oldBookPosition, newPosition, k);
            book.transform.localScale = Vector3.Lerp(bookSize, newScale, k);
            book.transform.localRotation = Quaternion.Slerp(oldBookRotation, newRotation, k);
            yield return null;
        }
        // set just in case
        book.transform.localPosition = newPosition; 
        book.transform.localRotation = newRotation; 
        book.transform.localScale = newScale;
    }

    // INTERFACES

    //hightlight

    public void setHighlight(bool value)
    {
        // we just show the ghost book if we set it to true and the slot is free and we have a book in our hands
        bookSlotGhost.SetActive(value && isFree && S_BookManager.instance.getTopBook() != null);
    }
}
