using UnityEngine;

public class S_PlayerController : MonoBehaviour
{
    private void Update()
    {
        if(S_PlayerInputActions.instance.inputs.UI.Pause.WasPressedThisFrame())
        {
            S_HUDManager.instance.togglePauseMenu();
        }
    }
}
