using TMPro;
using UnityEngine;

public class S_WorkBenchUI : MonoBehaviour
{
    [SerializeField] public GameObject workBenchPanel;
    public TextMeshPro bookTitle;
    public TextMeshProUGUI bookGenre;
    public TextMeshPro bookAuthor;
    public TextMeshProUGUI bookDate;

    public void updateWBInfo(SO_Book book)
    {
        if (book == null)
        {
            return;
        }

        bookTitle.text = book.title;
        bookGenre.text = book.genre.ToString();
        bookAuthor.text = book.author;
        bookDate.text = book.date;
    }
}
