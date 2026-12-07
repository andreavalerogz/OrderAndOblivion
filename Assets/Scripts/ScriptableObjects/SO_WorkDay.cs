using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WorkDay", menuName = "Scriptable Objects/WorkDay")]
public class SO_WorkDay : ScriptableObject
{
    public int day;
    // LIST OF BOOKS of the DAY
    public List<SO_Book> booksInWorkDay = new List<SO_Book>();
    public List<SO_Book> booksBanned = new List<SO_Book>();
    // Reglas del dia??
    public List<string> rulesInWorkDay = new List<string>();
    // headlines
    public List<SO_Headline> headlinesInWorkDay = new List<SO_Headline>();
    // getter
    public int getDay() { return day;  }

    public List<SO_Book> getBannedBooks()
    {
        foreach(SO_Book book in booksInWorkDay)
        {
            if(book.isBanned)
            {
                booksBanned.Add(book);
            }
        }
        return booksBanned;
    }
}
