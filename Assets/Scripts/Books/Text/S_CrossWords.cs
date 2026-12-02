using System.Globalization;
using TMPro;
using UnityEngine;

public class S_CrossWords : MonoBehaviour
{
    [SerializeField] private TextMeshPro pageText;
    [SerializeField] private Camera rednerCamera;

    private string baseText;
    private int[] wordStart;
    private int[] wordEnd;
    private bool[] isCrossed;

    private void Awake()
    {
        // get main camera
        rednerCamera = Camera.main;
    }

    // set text
    public void setText(string text)
    {
        baseText = text; // save it
        pageText.text = text;
        pageText.ForceMeshUpdate(); // update it

        TMP_TextInfo info = pageText.textInfo; // get info and how many words it has
        int numberWords = info.wordCount;

        for (int i = 0; i < numberWords; i++) // we iterate every word to save when it starts and it ends and ifits crossed (false default)
        {
            TMP_WordInfo wordInfo = info.wordInfo[i];
            wordStart[i] = info.characterInfo[wordInfo.firstCharacterIndex].index;
            wordEnd[i] = info.characterInfo[wordInfo.lastCharacterIndex].index;
            isCrossed[i] = false;
        }

        

    }
}
