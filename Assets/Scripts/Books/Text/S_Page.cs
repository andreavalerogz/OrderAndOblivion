using System.Collections;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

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
    private RectTransform currentStamp;

    //STATE
    private S_PageState state;

    [SerializeField] private S_EnterWorkBench wbEnterSC;
    //ANIMATOR
    S_PageAnim pageAnim;

    GameObject sealButton;
    public Image sealImage;
    public Image streakImage;

    private void OnEnable()
    {
        pageAnim = GetComponent<S_PageAnim>();
        if (GameManager.instance.isTutorial)
        {
            sealButton = GetComponent<S_SealTool>().sealButton;
            sealImage = GetComponent<S_SealTool>().sealImage;
            disableSeal();
        }

        if (GameManager.instance.isTutorial && S_BookManager.instance.getTopBook().bookData.ID == 1)
        {
            S_HUDManager.instance.showMessage("You can HIDE books to help the Rebellion.");
        }

    }
    public void initText(string text, S_PageState pageState)
    {
        state = pageState;

        baseText = text; // save original text
        crossedWords = 0;
        crossingWordsNum = 0;
        isAlteredDone = false;

        if (currentStamp != null) Destroy(currentStamp.gameObject);

        pageText.text = text;
        pageText.ForceMeshUpdate(); // update it
    
        info = pageText.textInfo; // get info and how many words it has
        numberWords = info.wordCount;

        wordStart = new int[numberWords];
        wordEnd = new int[numberWords];
        isCrossed = new bool[numberWords];
        needsCrossing = new bool[numberWords];
        stringBuilder = new StringBuilder(numberWords);

        if (state.crossed == null || state.crossed.Length != numberWords) state.crossed = new bool[numberWords];
        isCrossed = state.crossed;

        for (int i = 0; i < numberWords; i++) // we iterate every word to save when it starts and it ends and ifits crossed (false default)
        {
            TMP_WordInfo wordInfo = info.wordInfo[i];
            wordStart[i] = info.characterInfo[wordInfo.firstCharacterIndex].index;
            wordEnd[i] = info.characterInfo[wordInfo.lastCharacterIndex].index;

            if (wordStart[i] >= 2 && text[wordStart[i] - 1] == '[' && text[wordStart[i] - 2] == '[') { 
                needsCrossing[i] = true;
                crossingWordsNum++;
            }
            if (isCrossed[i]) crossedWords++;
        }
        updateText();

        if (state.isSealed) placeStamp(state.stampPos, false);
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

        isAlteredDone = crossingWordsNum > 0 && crossedWords == crossingWordsNum;
        if(isAlteredDone && GameManager.instance.isTutorial && !sealButton.GetComponent<Button>().enabled)
        {
            pageAnim.enableSealAnim();
            enableSeal();
        }
    }

    private void Update()
    {
        if (state == null) return;
        if (!isSealOn && !isStrikeOn) return;
        if (state.isSealed) return;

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
                if (!RectTransformUtility.RectangleContainsScreenPoint(pageRect, mousePosition, null)) return;

                Debug.Log("trying to seal");
                RectTransformUtility.ScreenPointToLocalPointInRectangle(pageRect, mousePosition, null, out Vector2 point);
                placeStamp(point);
                state.isSealed = true;
                state.stampPos = point;
                isAlteredDone = crossingWordsNum > 0 && crossedWords == crossingWordsNum;
                StartCoroutine(exit());

                S_BookInstance book = S_BookManager.instance.getTopBook();
                if (book != null) book.isModified = true;
                isSealOn = false;
                S_BookManager.instance.updateOutlineTutorial(S_BookManager.instance.getTopBook());
            }
        }
    }

    private void placeStamp(Vector2 point, bool playSound = true)
    {
        Debug.Log("stamp placed");
        if (S_AudioManager.instance != null && playSound) S_AudioManager.instance.playAudioSound(stampSound, 1f);
        currentStamp = Instantiate(stampPrefab, pageRect);
        currentStamp.localPosition = point;
        isSealOn = false;
        isStrikeOn = false;
    }

    void enableSeal()
    {
        pageAnim.enableSealAnim();
        sealImage.color = new Color32(182, 182, 182, 255);
        sealButton.GetComponent<Button>().enabled = true;
    }

    void disableSeal()
    {
        sealButton.GetComponent<Button>().enabled = false;
        sealImage.color = new Color32(142, 142, 142, 114);
    }

    private void OnDisable()
    {
        enableSeal();
    }

    IEnumerator exit()
    {
        yield return new WaitForSeconds(1f);

        wbEnterSC.exit();
        wbEnterSC.exitCamera();
    }
}
