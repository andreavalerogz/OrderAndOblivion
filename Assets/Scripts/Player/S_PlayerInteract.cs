using GLTFast.Schema;
using Unity.VisualScripting;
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

    [SerializeField] private S_CabinetManager hiddenCabinetSC;
    void Awake()
    {
        interactuableMask = LayerMask.GetMask("Interactuable");
        shelveMask = LayerMask.GetMask("Shelve");
    }
    private void Start()
    {
        foreach(GameObject cabinet in hiddenCabinetSC.cabinets)
        {
            cabinet.GetComponent<S_HiddenCabinet>().onStateChanged += tutorialMessage;
        }
    }

    private void OnDestroy()
    {
        foreach (GameObject cabinet in hiddenCabinetSC.cabinets)
        {
            if (cabinet != null) cabinet.GetComponent<S_HiddenCabinet>().onStateChanged -= tutorialMessage;
        }
            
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
            //Debug.Log("Did Hit w: " + newTarget.name);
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

        //if (!GameManager.instance.isTutorial) return;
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
        string message = null;

        if (currentTarget != null)
        {
            bool hasBook = S_BookManager.instance.getTopBook() != null;
            bool isBookModified = false;
            if (S_BookManager.instance.getTopBook() != null) isBookModified = S_BookManager.instance.getTopBook().isModified;

            if (currentTarget.GetComponent<S_BookInstance>() != null)
                message = "Press E to pick up";
            else if (hasBook && currentTarget.GetComponent<S_WorkBench>() != null && !isBookModified)
                message = "Press E to Interact";
            else if (hasBook && currentTarget.GetComponent<S_Chimney>() != null)
                message = "Press E to BURN book";
            else if (hasBook && currentTarget.GetComponent<S_BookShelf>() != null && isBookModified)
                message = "Press E to PLACE book";
            else message = updateCabinetMessage(hasBook, isBookModified);
        }

        if (message != null) S_HUDManager.instance.showMessage(message);
        else S_HUDManager.instance.hideMessage();
    }

    public string updateCabinetMessage(bool hasBook, bool isBookModified)
    {
        if (currentTarget.GetComponent<S_HiddenCabinet>())
        {
            S_HiddenCabinet cabinet = currentTarget.GetComponent<S_HiddenCabinet>();

            if (cabinet.isOpen)
            {
                if (hasBook && !isBookModified) return "Press E to HIDE book \n <i>(DROP all books to close it)</i>";
                else return "Press E to CLOSE cabinet";
            }
            else return "Press E to OPEN cabinet";
        }
        return null;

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
