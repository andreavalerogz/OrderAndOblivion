using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class S_Page : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI pageText;

    private string baseText; // original text

    // for every word, the start and the end
    private int[] wordStart; 
    private int[] wordEnd;
    private bool[] isCrossed;

    int numberWords;
    TMP_TextInfo info;

    [SerializeField] public bool isStrikeOn = false;
    private StringBuilder stringBuilder;

    public void initText(string text)
    {
        baseText = text; // save original text
        pageText.text = text;
        pageText.ForceMeshUpdate(); // update it

        info = pageText.textInfo; // get info and how many words it has
        numberWords = info.wordCount;

        wordStart = new int[numberWords];
        wordEnd = new int[numberWords];
        isCrossed = new bool[numberWords];
        stringBuilder = new StringBuilder(numberWords);

        for (int i = 0; i < numberWords; i++) // we iterate every word to save when it starts and it ends and ifits crossed (false default)
        {
            TMP_WordInfo wordInfo = info.wordInfo[i];
            wordStart[i] = info.characterInfo[wordInfo.firstCharacterIndex].index;
            wordEnd[i] = info.characterInfo[wordInfo.lastCharacterIndex].index;
            isCrossed[i] = false;
        }
    }

    // UPDATE text
    public void updateText()
    {
        Debug.Log("updating text...");
        stringBuilder.Clear();
        int index = 0; // which letter are we on
        for (int i = 0; i < numberWords; i++) // itrate text
        {
            int areSpaces = wordStart[i] - index; // if there are spaces in the word (complicado que flipas dios mio)
            if(areSpaces > 0)
            {
                string space = baseText.Substring(index, areSpaces);
                stringBuilder.Append(space); // add spaces
            }

            string word = baseText.Substring(wordStart[i], wordEnd[i] - wordStart[i] + 1); // susbtract word
            if (isCrossed[i]) // if it is crossed, label it
            {
                word = "<s>" + word + "</s>";
            }
            stringBuilder.Append(word); // word on the builder
            index = wordEnd[i] + 1; // update index
        }
        pageText.text = stringBuilder.ToString();
        pageText.ForceMeshUpdate();
    }

    private void Update()
    {
        if (isStrikeOn && S_PlayerInputActions.instance.inputs.WorkBench.LeftButton.WasPressedThisFrame())
        {
            int wordNumber = TMP_TextUtilities.FindIntersectingWord(pageText, Mouse.current.position.ReadValue(), null);
            if (wordNumber != -1 && !isCrossed[wordNumber])
            {
                isCrossed[wordNumber] = true;
                updateText();
            }

        }
    }
}
