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

    [SerializeField] public S_WorkBenchUI workBenchUI;

    [SerializeField] public GameObject messageUI;

    [SerializeField] private GameObject menuPause;
    private bool isPaused = false;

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
}
