using GLTFast.Schema;
using UnityEngine;

public class S_PlayerInteract : MonoBehaviour
{
    LayerMask interactuableMask; // pickup layer
    LayerMask shelveMask; // pickup layer
    [SerializeField] private float maxDistance = 5f;

    // OUTLINE
    GameObject currentTarget;
    GameObject currentShelve;
    I_Highlight currentHighlight;

    void Awake()
    {
        interactuableMask = LayerMask.GetMask("Interactuable");
        shelveMask = LayerMask.GetMask("Shelve");
    }

    // outline.enabled
    void Update()
    {
        // what are we lookin? 
        calculateTarget();
        calculateShelve();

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
            if(currentHighlight != null) setOutline(currentHighlight, true);
        }

        if (!GameManager.instance.isTutorial) return;
        tutorialMessage();

    }

    void calculateShelve()
    {
        GameObject newTarget = null;
        RaycastHit hit;
        // if it hits we have a target
        if (Physics.Raycast(transform.position, transform.forward, out hit, maxDistance, shelveMask))
        {
            newTarget = hit.collider.gameObject;
            // Debug.Log("Did Hit w: " + newTarget.name);
        }

        // if its the same one as last time (we didnt change looking) returns
        if (newTarget == currentShelve) return;
        currentShelve = newTarget;

        shelveLookAt();
    }

    void setOutline(I_Highlight highlight, bool value)
    {
        if(highlight != null) highlight.setHighlight(value);
    }

    void tutorialMessage()
    {
        bool lookingAtBook = false;
        if (currentTarget != null && currentTarget.GetComponent<S_BookInstance>() != null) lookingAtBook = true;

        if (lookingAtBook) S_HUDManager.instance.showMessage("Press E to Interact");
        else S_HUDManager.instance.hideMessage();
    }

    void shelveLookAt()
    {
        if (currentShelve != null)
        {
            S_HUDManager.instance.shelvePanelVisibility(currentShelve, true);
        }
        else S_HUDManager.instance.shelvePanelVisibility(currentShelve, false);
    }
}
