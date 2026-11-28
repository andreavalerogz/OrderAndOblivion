using Unity.VisualScripting;
using UnityEngine;

// enter workbench 
public class S_EnterWorkBench : MonoBehaviour, I_Interact
{
    [SerializeField] private GameObject playerCamera;
    [SerializeField] private GameObject deskCamera;

    [SerializeField] private GameObject playerHand;

    // when the player interacts 
    public void Interact(GameObject player)
    {
        enterCamera();
        enter();
    }

    private void enterCamera()
    {
        S_PlayerInputActions.instance.inputs.Player.Disable();
        S_PlayerInputActions.instance.inputs.WorkBench.Enable();
        deskCamera.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        playerCamera.SetActive(false);
    }

    private void exitCamera()
    {
        S_PlayerInputActions.instance.inputs.Player.Enable();
        S_PlayerInputActions.instance.inputs.WorkBench.Disable();
        deskCamera.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        playerCamera.SetActive(true);
    }

    private void Update()
    {
        if (S_PlayerInputActions.instance.inputs.WorkBench.Exit.WasPressedThisFrame())
        {
            exitCamera();
            exit();
        }
    }

    void enter()
    {
        gameObject.GetComponent<S_WorkBench>().initializeWorkBench();
        playerHand.SetActive(false);
    }

    void exit()
    {
        gameObject.GetComponent<S_WorkBench>().closeWorkBench();
        playerHand.SetActive(true);
    }
}


