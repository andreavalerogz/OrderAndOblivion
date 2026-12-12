using Unity.VisualScripting;
using UnityEngine;

public class S_BookSpawner : MonoBehaviour
{
    SO_WorkDay workday;
    [SerializeField] private GameObject bookPrefab;

    public void spawnBooks()
    {
        workday = GameManager.instance.currentWorkDay;
        if (workday == null) return;
        foreach(SO_Book bookData in workday.booksInWorkDay)
        {
            GameObject newBook = Instantiate(bookPrefab, transform.position, Quaternion.identity);
            newBook.GetComponent<S_BookInstance>().setBookData(bookData);
            newBook.transform.SetParent(gameObject.transform);
            // GOD MODE REMEMBER 
            // newBook.GetComponent<S_BookInstance>().isModified = true;
            if (bookData.startsModified) newBook.GetComponent<S_BookInstance>().isModified = true;

            if (GameManager.instance.isTutorial)
            {
                if (bookData.isTutorialBook) newBook.GetComponent<S_BookInstance>().setHighlight(true);
            }
        }
    }
}
