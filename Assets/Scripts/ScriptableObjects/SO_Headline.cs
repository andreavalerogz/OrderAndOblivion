using UnityEngine;

[CreateAssetMenu(fileName = "SO_Headline", menuName = "Scriptable Objects/SO_Headline")]
public class SO_Headline : ScriptableObject
{
    [TextArea(3, 10)]
    public string headline;
    [TextArea(3, 10)]
    public string text;
    public BOOK_STATE bookSTATEcondition;
    public SO_Book bookCondition;


    public bool hasBookCondition = false;
    public bool condition = false;
    public int priority = 0;

    public bool checkConditionByBook()
    {
        if(bookCondition != null && hasBookCondition != false)
        {
            D_BookDecision decision = S_BookRegistry.instance.getBookDecision(bookCondition.ID);
            if (decision.getBookState() == bookSTATEcondition) return true;
        }
        return false;
    }
}
