using UnityEngine;

public class S_HUDManager : MonoBehaviour
{
    // HUD MANAGER SIGLEtON
    public static S_HUDManager instance;

    [SerializeField] public S_WorkBenchUI workBenchUI;
    [SerializeField] private GameObject bookInfoPanel;

    [SerializeField] public GameObject messageUI;

    private void Awake()
    {
        if (instance != null && instance != this) // destroy if we already have one
        {
            Destroy(gameObject);
            return;
        }

        instance = this; // instance and dont destroy just in case
        DontDestroyOnLoad(gameObject);
    }

    //
    public void showWBUI(SO_Book book)         
    {
        bookInfoPanel.SetActive(false);
        workBenchUI.workBenchPanel.SetActive(true);
        workBenchUI.updateWBInfo(book);
    }

    public void hideWBUI()
    {
        workBenchUI.workBenchPanel.SetActive(false);
        bookInfoPanel.SetActive(true);
    }

    public void showMessage(string message)
    {
        messageUI.SetActive(true);
        messageUI.GetComponent<S_Message>().setText(message);
    }

    public void hideMessage()
    {
        messageUI.SetActive(false);
    }
}
