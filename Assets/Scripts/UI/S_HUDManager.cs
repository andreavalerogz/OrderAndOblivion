using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using static GameManager;
using static UnityEngine.Rendering.DebugUI;

public class S_HUDManager : MonoBehaviour
{
    // HUD MANAGER SIGLEtON
    public static S_HUDManager instance;
    Animator anim;
    private void Awake()
    {
        if (instance != null && instance != this) // destroy if we already have one
        {
            Destroy(gameObject);
            return;
        }

        instance = this; // instance and dont destroy just in case
        anim = GetComponent<Animator>();
    }

    // MESSAGE HUD
    [Header("UI Message")]
    [SerializeField] public GameObject messageUI;

    // START DAY HUD
    [Header("StartDay HUD")]
    [SerializeField] private GameObject startDay;
    [SerializeField] private TextMeshProUGUI dayRules;
    [SerializeField] public TextMeshProUGUI dayIntro;


    //WORKBENCH UI
    [Header("UI Workbench")]
    [SerializeField] public S_WorkBenchUI workBenchUI;


    [Header("HUD")]
    [SerializeField] private GameObject dayInfo;
    [SerializeField] private GameObject suspicionBar;
    [SerializeField] private GameObject rebellionBar;
    [SerializeField] private S_MisionContainer misionContainer;

    //PAUSE
    [Header("Pause")]
    [SerializeField] private GameObject menuPause;
    [SerializeField] private GameObject normalPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject exitPanel;
    [SerializeField] private TextMeshProUGUI pausedDay;
    [SerializeField] private TextMeshProUGUI pausedTime;
    public bool isPaused = false;

    [Header("Resume Day")]
    [SerializeField] private TextMeshProUGUI DayText;
    [SerializeField] private TextMeshProUGUI dayHUD;
    [SerializeField] private GameObject resumePanel;
    [SerializeField] private S_Clock clockSC;

    // END DAY
    [Header("End Day HUD")]
    [SerializeField] private TextMeshProUGUI headline;
    [SerializeField] private TextMeshProUGUI headlineText;
    [SerializeField] private GameObject newspaperPanel;


    [Header("Game Over")]
    [SerializeField] private S_GameOver gameoverSC;

    [Header("Shelves UI")]
    [SerializeField] private GameObject shelvePanel;
    [SerializeField] private TextMeshProUGUI shelveName;

    public Coroutine resumeRoutine;

    private float fadeTime = 1.0f;

    // esto es BRUTAL
    bool nextPressed() => S_PlayerInputActions.instance.inputs.UI.Next.WasPressedThisFrame();

    // START 
    private void Start()
    {
        GameManager.instance.onDayStarted += onDayStarted;
        GameManager.instance.onDayEnded += () => resumeRoutine = StartCoroutine(resumeDay());
        GameManager.instance.onGameOver += showGameOver;
        updateDay();
    }

    void updateRules()
    {
        if (GameManager.instance.currentWorkDay == null || GameManager.instance.currentWorkDay.rulesInWorkDay.Count <= 0) return;
        dayRules.text = "";
        foreach (string rule in GameManager.instance.currentWorkDay.rulesInWorkDay)
        {
            dayRules.text += "- " + rule + "\n";
        }
    }
    // SHOW HIDE WORKBENCH UI
    public void showWBUI(SO_Book book)         
    {
        workBenchUI.updateWBInfo(book);
    }


    // SHOW HIDE MESSAGE
    public void showMessage(string message)
    {
        messageUI.SetActive(true);
        messageUI.GetComponent<S_Message>().setText(message);
    }

    public void hideMessage()
    {
        messageUI.SetActive(false);
    }

    bool isMessageActive()
    {
        if (messageUI.activeInHierarchy) return true;
        return false;
    }

    // SHOW HIDE PAUSE MENU
    public void togglePauseMenu()
    {
        isPaused = !isPaused;
        menuPause.SetActive(isPaused);

        updateTimeDayPaused();
        if (isPaused) {
            misionContainer.gameObject.SetActive(false);
            dayInfo.SetActive(false);
            normalPanel.SetActive(true);
            settingsPanel.SetActive(false);
            exitPanel.SetActive(false);
            S_PlayerInputActions.instance.DisablePlayerControls();

            Time.timeScale = 0;
        }
        else {
            misionContainer.gameObject.SetActive(true);
            dayInfo.SetActive(true);
            S_PlayerInputActions.instance.EnablePlayerControls();
            Time.timeScale = 1;
        }
    }   

    void updateTimeDayPaused()
    {
        pausedTime.text = clockSC.hourText.text;
        pausedDay.text = "Day " + GameManager.instance.day.ToString();
    }

    // DAY END
    IEnumerator resumeDay()
    {
        yield return null; 
        if (GameManager.instance.gameOver) yield break;

        S_PlayerInputActions.instance.DisablePlayerControls();
        DayText.text = "Day " + GameManager.instance.day + " completed.";
        resumePanel.SetActive(true);

        Newspaper();
        yield return new WaitUntil(nextPressed);

        resumePanel.SetActive(false);
        fadeout();
        yield return new WaitForSeconds(fadeTime);

        showNewspaper();
        yield return new WaitUntil(nextPressed);

        Debug.Log("loading...");
        newspaperPanel.SetActive(false);

        if (GameManager.instance.day + 1 == 3)
        {
            GameManager.instance.endDayThree();
            yield break;
        }
            


        GameManager.instance.startNextDay();
        anim.SetTrigger("startday");

        yield return null;
        yield return new WaitUntil(nextPressed);

        anim.SetTrigger("fadein");
        yield return new WaitForSeconds(fadeTime);
        S_PlayerInputActions.instance.EnablePlayerControls();
    }

    public void showGameOver(GAMEOVER_REASON reason)
    {
        if (resumeRoutine != null) StopCoroutine(resumeRoutine);

        S_PlayerInputActions.instance.DisablePlayerControls();
        Debug.Log("GAMEOVER SHOOWWWWWWWW");

        gameoverSC.show(reason);
        gameOverNewspaper(reason);
    }

    public void Newspaper()
    {
        SO_Headline hl = GetComponent<S_SelectNewspaper>().selectHeadline();
        
        headline.text = hl.headline;
        headlineText.text = hl.text;
    }

    public void gameOverNewspaper(GAMEOVER_REASON reason)
    {
        SO_Headline hl =  GetComponent<S_SelectNewspaper>().gameOverHeadline(reason);

        headline.text = hl.headline;
        headlineText.text = hl.text;
    }

    public void fadeout()
    {
        resumePanel.SetActive(false);
        anim.SetTrigger("fadeout");
    }
    public void showNewspaper()
    {
        newspaperPanel.SetActive(true);
        newspaperPanel.GetComponent<S_Typeletters>().text = headline;
        newspaperPanel.GetComponent<S_Typeletters>().Play();
    }

    void onDayStarted(int day)
    {
        updateDay();
    }

    void updateDay()
    {
        dayHUD.text = "Day " + GameManager.instance.day;
        updateRules();
    }

    // SHOW SHELVE PANEL

    public void shelvePanelVisibility(GameObject shelve, bool value)
    {
        shelvePanel.SetActive(value);
        if(value) shelveName.text = shelve.GetComponent<S_BookShelf>().bShelfGenre.ToString();
    }

    public void mainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SCN_MainMenu");
    }

    public void showGauges()
    {
        suspicionBar.SetActive(true);
        rebellionBar.SetActive(true);
    }
    public void hideGauges()
    {
        suspicionBar.SetActive(false);
        rebellionBar.SetActive(false);
    }

    /*
    private void Update()
    {

        if(GameManager.instance.isTutorial && isMessageActive() && misionContainer.isOpen)
        {
            if (S_PlayerInputActions.instance.inputs.Player.Misions.WasPressedThisFrame()) {
                Debug.Log("AAAAAAAAAAAA");
                hideMessage();
                S_PlayerInputActions.instance.EnablePlayerControls();
            }
        }
    }
    */

    public void temporalMessage(string message)
    {
        StartCoroutine(showTempoMessage(message));
    }

    IEnumerator showTempoMessage(string message)
    {
        showMessage(message);
        yield return new WaitForSecondsRealtime(3f);
        hideMessage();
    }
}
