using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class S_EndDayResume : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dayCompletedText;
    // BOOKS VALUES
    [SerializeField] private TextMeshProUGUI bModifiedValue;
    [SerializeField] private TextMeshProUGUI bHiddenValue;
    [SerializeField] private TextMeshProUGUI bBurnedValue;

    // GAUGES VALUES
    [SerializeField] private TextMeshProUGUI suspitionValue;
    [SerializeField] private TextMeshProUGUI rebellionValue;

    private void OnEnable()
    {
        dayCompletedText.text = "Day " + GameManager.instance.day + " completed.";
        dayCompletedText.GetComponent<S_Typeletters>().Play();

        updateValues();
        S_PlayerInputActions.instance.DisablePlayerControls();
    }

    void updateValues()
    {
        int[] bookValues = S_BookRegistry.instance.getBookValues();

        bModifiedValue.text = bookValues[0].ToString("00");
        bHiddenValue.text = bookValues[1].ToString("00");
        bBurnedValue.text = bookValues[2].ToString("00");

        suspitionValue.text = GameManager.instance.suspicionValue.ToString("00");
        rebellionValue.text = GameManager.instance.rebellionValue.ToString("00");
    }

    private void Update()
    {
        if(S_PlayerInputActions.instance.inputs.UI.Next.WasPressedThisFrame())
        {
            S_HUDManager.instance.fadeout();
        }
    }
    void bannedBooksCheck()
    {
        List<SO_Book> bannedBooks = GameManager.instance.currentWorkDay.getBannedBooks();

        foreach(SO_Book bannedBook in bannedBooks)
        {
            int bookID = bannedBook.ID;
            if (S_BookRegistry.instance.getBookDecision(bookID).getBookState() != BOOK_STATE.Burned)
            {
                GameManager.instance.suspicionValue -= 4;
                suspitionValue.text = GameManager.instance.suspicionValue.ToString("00");
            }

        }
    }
}
