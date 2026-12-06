using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class S_HUDManager : MonoBehaviour
{
    // HUD MANAGER SIGLEtON
    public static S_HUDManager instance;
    private void Awake()
    {
        if (instance != null && instance != this) // destroy if we already have one
        {
            Destroy(gameObject);
            return;
        }

        instance = this; // instance and dont destroy just in case
    }

    private void Start()
    {
        GameManager.instance.onDayChanged += updateNewsPaperDay;
        updateDay(GameManager.instance.day);
    }

    [SerializeField] public S_WorkBenchUI workBenchUI;

    [SerializeField] public GameObject messageUI;
    //PAUSE

    [SerializeField] private GameObject menuPause;
    private bool isPaused = false;

    [SerializeField] private TextMeshProUGUI DayText;
    [SerializeField] private TextMeshProUGUI dayHUD;
    [SerializeField] private GameObject newspaperPanel;

    // SHOW HIDE WORKBENCH UI
    public void showWBUI(SO_Book book)         
    {
        workBenchUI.updateWBInfo(book);
    }

    public void hideWBUI()
    {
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

    public void updateNewsPaperDay(int day)
    {
        DayText.text = "Day " + day + " completed.";
        newspaperPanel.SetActive(true);
    }

    void updateDay(int day)
    {
        dayHUD.text = "Day " + day;
    }
}
