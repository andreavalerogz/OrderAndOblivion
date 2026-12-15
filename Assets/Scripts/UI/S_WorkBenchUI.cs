using NUnit.Framework;
using TMPro;
using UnityEngine;

public class S_WorkBenchUI : MonoBehaviour
{
    
    [Header("Table Book")]
    public TextMeshPro bookTitle;

    public TextMeshPro bookAuthor;

    [Header("UI Workbench")]
    [SerializeField] public GameObject workBenchPanel;
    // public TextMeshProUGUI bookTitleUI;
    public TextMeshProUGUI bookAuthorUI;
    public TextMeshProUGUI bookDateUI;
    public TextMeshProUGUI bookGenreUI;

    //[SerializeField] public TextMeshProUGUI dayRulesList;


    /*
    private void Start()
    {
        dayRulesList.text = "";
        foreach (string rule in GameManager.instance.currentWorkDay.rulesInWorkDay)
        {
            dayRulesList.text += "- " + rule + "\n";
        }
    }
    */

    public void updateWBInfo(SO_Book book)
    {
        if (book == null)
        {
            return;
        }

        bookTitle.text = book.title;
        bookAuthor.text = book.author;

        //bookTitleUI.text = book.title;
        bookAuthorUI.text = book.author;
        bookGenreUI.text = book.genre.ToString();
        bookDateUI.text = book.date;
    }
}
