using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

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


    //WORKBENCH UI
    [Header("UI Workbench")]
    [SerializeField] public S_WorkBenchUI workBenchUI;


    //PAUSE
    [Header("Pause")]
    [SerializeField] private GameObject menuPause;
    public bool isPaused = false;

    [SerializeField] private TextMeshProUGUI DayText;
    [SerializeField] private TextMeshProUGUI dayHUD;
    [SerializeField] private GameObject resumePanel;

    // END DAY
    [Header("End Day HUD")]
    [SerializeField] private TextMeshProUGUI headline;
    [SerializeField] private TextMeshProUGUI headlineText;
    [SerializeField] private GameObject newspaperPanel;

    [Header("Shelves UI")]
    [SerializeField] private GameObject shelvePanel;
    [SerializeField] private TextMeshProUGUI shelveName;

    // START 
    private void Start()
    {
        GameManager.instance.onDayChanged += updateResumeDay;
        updateDay(GameManager.instance.day);

        updateRules();
    }


    void updateRules()
    {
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

    // SHOW HIDE PAUSE MENU
    public void togglePauseMenu()
    {
        isPaused = !isPaused;
        menuPause.SetActive(isPaused);
        if (isPaused) { 
            S_PlayerInputActions.instance.DisablePlayerControls();
        }
        else { 
            S_PlayerInputActions.instance.EnablePlayerControls();
        }
    }   

    // DAY END
    public void updateResumeDay(int day, bool gameover)
    {
        if (gameover)
        {
            // GAMEOVER PANTALLA!!!
            DayText.text = "Day " + day + " FAILED.";
            resumePanel.SetActive(true);
        }
        else
        {
            DayText.text = "Day " + day + " completed.";
            Newspaper();
            resumePanel.SetActive(true);
        }
    }

    public void Newspaper()
    {
        SO_Headline hl = GetComponent<S_SelectNewspaper>().selectHeadline();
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
        GetComponent<S_Typeletters>().text = headline;
        GetComponent<S_Typeletters>().Play();
    }
    void updateDay(int day)
    {
        dayHUD.text = "Day " + day;
    }

    // SHOW SHELVE PANEL

    public void shelvePanelVisibility(GameObject shelve, bool value)
    {
        shelvePanel.SetActive(value);
        if(value) shelveName.text = shelve.GetComponent<S_BookShelf>().bShelfGenre.ToString();
    }

    private void Update()
    {
        if(GetComponent<S_Typeletters>().ended || S_PlayerInputActions.instance.inputs.UI.Next.WasPressedThisFrame() || GameManager.instance.isTutorial)
        {
            anim.SetTrigger("fadein");
        }
    }
}
