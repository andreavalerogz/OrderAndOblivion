using Unity.VisualScripting;
using UnityEngine;

// enter workbench 
public class S_EnterWorkBench : MonoBehaviour, I_Interact
{
    [SerializeField] private GameObject playerCamera;
    [SerializeField] private GameObject deskCamera;

    [SerializeField] private GameObject playerHand;
    [SerializeField] private GameObject canvasBook;

    // when the player interacts 
    public void Interact(GameObject player)
    {
        // if the book is modified, cant enter the workbench
        if (S_BookManager.instance.getTopBook().isModified) return;
        enterCamera();
        enter();
    }

    public void enterCamera()
    {
        S_PlayerInputActions.instance.inputs.Player.Disable();
        S_PlayerInputActions.instance.inputs.WorkBench.Enable();
        deskCamera.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        playerCamera.SetActive(false);
        S_HUDManager.instance.hideMessage();

    }

    public void exitCamera()
    {
        S_PlayerInputActions.instance.inputs.Player.Enable();
        S_PlayerInputActions.instance.inputs.WorkBench.Disable();
        deskCamera.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        playerCamera.SetActive(true);
        canvasBook.SetActive(false);

        if(GameManager.instance.isTutorial && S_BookManager.instance.getTopBook().bookData.ID == 1)
        {
            S_HUDManager.instance.showMessage("You can HIDE books to help the Rebellion.");
        }
    }



    void enter()
    {
        gameObject.GetComponent<S_WorkBench>().initializeWorkBench();
        playerHand.SetActive(false);
    }

    public void exit()
    {
        gameObject.GetComponent<S_WorkBench>().closeWorkBench();
        playerHand.SetActive(true);
    }
}


