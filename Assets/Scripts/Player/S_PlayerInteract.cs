using UnityEngine;

public class S_PlayerInteract : MonoBehaviour
{
    LayerMask interactuableMask; // pickup layer
    [SerializeField] private float maxDistance = 20f;

    // OUTLINE
    GameObject currentTarget;
    I_Highlight currentHighlight;

    void Awake()
    {
        interactuableMask = LayerMask.GetMask("Interactuable");
    }

    // outline.enabled
    void Update()
    {
        // what are we lookin?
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
        // if it hits we have a target
        if (Physics.Raycast(transform.position, transform.forward, out hit, maxDistance, interactuableMask))
        {
            newTarget = hit.collider.gameObject;
            // Debug.Log("Did Hit w: " + newTarget.name);
        }

        // if its the same one as last time (we didnt change looking) returns
        if (newTarget == currentTarget) return;

        // sets the outline false to the last one, and changes the target (and its highlight to on)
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
