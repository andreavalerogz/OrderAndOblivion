using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WorkDay", menuName = "Scriptable Objects/WorkDay")]
public class SO_WorkDay : ScriptableObject
{
    public int day;
    // LIST OF BOOKS of the DAY
    public List<SO_Book> booksInWorkDay = new List<SO_Book>();
    // Reglas del dia??

    // getter
    public int getDay() { return day;  }
        
}
