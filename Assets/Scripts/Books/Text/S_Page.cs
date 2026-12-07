using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class S_Page : MonoBehaviour
{
    // PAGE
    [SerializeField] private TextMeshProUGUI pageText;
    [SerializeField] private RectTransform pageRect;

    private string baseText; // original text

    // for every word, the start and the end
    private int[] wordStart; 
    private int[] wordEnd;

    // if its crossed or needs to be
    private bool[] isCrossed;
    private bool[] needsCrossing;
    private int crossingWordsNum = 0;
    private int crossedWords = 0;

    private bool isSealed = false;

    int numberWords;
    TMP_TextInfo info;

    public bool isAlteredDone = false;
    public bool isBeingAltered = false;

    // TOOLS
    [SerializeField] public bool isStrikeOn = false;
    [SerializeField] public bool isSealOn = false;
    [SerializeField] private AudioClip stampSound;
    [SerializeField] private AudioClip crossSound;

    [SerializeField] public RectTransform stampPrefab;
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
        needsCrossing = new bool[numberWords];
        stringBuilder = new StringBuilder(numberWords);

        for (int i = 0; i < numberWords; i++) // we iterate every word to save when it starts and it ends and ifits crossed (false default)
        {
            TMP_WordInfo wordInfo = info.wordInfo[i];
            wordStart[i] = info.characterInfo[wordInfo.firstCharacterIndex].index;
            wordEnd[i] = info.characterInfo[wordInfo.lastCharacterIndex].index;
            isCrossed[i] = false;

            if (wordStart[i] >= 2 && text[wordStart[i] - 1] == '[' && text[wordStart[i] - 2] == '[') { 
                needsCrossing[i] = true;
                crossingWordsNum++;
            }
            else needsCrossing[i] = false;
        }

        updateText();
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
                stringBuilder.Append(space.Replace("[[", "").Replace("]]", ""));
            }

            string word = baseText.Substring(wordStart[i], wordEnd[i] - wordStart[i] + 1); // susbtract word
            if (isCrossed[i]) // if it is crossed, label it
            {
                //word = "<s>" + word + "</s>";
                word = "<mark=#000000FF>" + word + "</mark>";
            }
            stringBuilder.Append(word); // word on the builder
            index = wordEnd[i] + 1; // update index
        }

        if (index < baseText.Length)
        {
            stringBuilder.Append(baseText.Substring(index).Replace("[[", "").Replace("]]", ""));
        }

        pageText.text = stringBuilder.ToString();
        pageText.ForceMeshUpdate();
    }

    private void Update()
    {
        if (!isSealOn && !isStrikeOn) return;
        if (isSealed) return;

        if (S_PlayerInputActions.instance.inputs.WorkBench.LeftButton.WasPressedThisFrame())
        {
            if (isStrikeOn)
            {
                int wordNumber = TMP_TextUtilities.FindIntersectingWord(pageText, Mouse.current.position.ReadValue(), null);
                if (wordNumber != -1 && !isCrossed[wordNumber] && needsCrossing[wordNumber])
                {
                    if(S_AudioManager.instance != null) S_AudioManager.instance.playAudioSound(crossSound, 1f);
                    isCrossed[wordNumber] = true;
                    isBeingAltered = true;
                    crossedWords++;
                    updateText();
                }
            }

            if(isSealOn)
            {
                Vector2 mousePosition = Mouse.current.position.ReadValue();
                Debug.Log(mousePosition);
                if (!RectTransformUtility.RectangleContainsScreenPoint(pageRect, mousePosition, null) || isSealed) return;

                Debug.Log("trying to seal");
                RectTransformUtility.ScreenPointToLocalPointInRectangle(pageRect, mousePosition, null, out Vector2 point);
                placeStamp(point);
                isSealed = true;
            }
        }

        if (crossedWords == crossingWordsNum) isAlteredDone = true;
    }

    private void placeStamp(Vector2 point)
    {
        Debug.Log("stamp placed");
        if (S_AudioManager.instance != null) S_AudioManager.instance.playAudioSound(stampSound, 1f);
        RectTransform stamp = Instantiate(stampPrefab, pageRect);
        stamp.localPosition = point;
    }
}
