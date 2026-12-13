using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;

public class S_UIMainMenu : MonoBehaviour
{
    // [SerializeField] private GameObject B_NewGame;
    // [SerializeField] private GameObject B_Options;
    // [SerializeField] private GameObject B_Exit;

    public void onNewGameClick()
    {
        GetComponent<Animator>().SetTrigger("fadeout");
    }

    public void loadGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    [SerializeField] private GameObject StartMenu;
    [SerializeField] private GameObject MainMenu;
    [SerializeField] private GameObject CreditsMenu;

    private void Awake()
    {
        StartMenu.SetActive(true);
        MainMenu.SetActive(false);
    }

    private void Update()
    {
        if(Keyboard.current.anyKey.wasPressedThisFrame)
        {
            MainMenu.SetActive(true);
            StartMenu.SetActive(false);
        }
    }

    public void onCreditsClick()
    {
        if(!CreditsMenu.activeInHierarchy) CreditsMenu.SetActive(true);
        MainMenu.SetActive(false);
    }

    public void onCreditsBackClick()
    {
        if (CreditsMenu.activeInHierarchy) CreditsMenu.SetActive(false);
        MainMenu.SetActive(true);
    }

    public void onExitClick()
    {
        Application.Quit();
    }
}
