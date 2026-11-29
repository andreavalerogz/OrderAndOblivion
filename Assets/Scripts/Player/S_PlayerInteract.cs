using UnityEngine;

public class S_PlayerInteract : MonoBehaviour
{
    LayerMask interactuableMask; // pickup layer
    [SerializeField] private float maxDistance = 20f;
    GameObject currentTarget;
    I_Highlight currentHighlight;

    void Awake()
    {
        interactuableMask = LayerMask.GetMask("Interactuable");
    }

    // outline.enabled
    void Update()
    {
        calculateTarget();

        if (S_PlayerInputActions.instance.inputs.Player.Interact.WasPressedThisFrame()) // player presses E
        {
            if (currentTarget != null) currentTarget.GetComponent<I_Interact>().Interact(gameObject);
        }
    }

    void calculateTarget()
    {
        GameObject newTarget = null;
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, maxDistance, interactuableMask))
        {
            newTarget = hit.collider.gameObject;
            // Debug.Log("Did Hit w: " + newTarget.name);
        }

        if (newTarget == currentTarget) return;

        setOutline(currentHighlight, false);
        currentTarget = newTarget;
        if (newTarget != null)
        {
            currentHighlight = currentTarget.GetComponent<I_Highlight>();
            setOutline(currentHighlight, true);
        }

    }

    void setOutline(I_Highlight highlight, bool value)
    {
        if(highlight != null) highlight.setHighlight(value);
    }

}
