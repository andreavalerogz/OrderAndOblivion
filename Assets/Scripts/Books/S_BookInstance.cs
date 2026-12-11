using Unity.VisualScripting;
using UnityEngine;

public class S_BookInstance : MonoBehaviour, I_Interact, I_Highlight
{
    public SO_Book bookData;
    Outline outline;
    public bool isModified = false;

    // PAGES
    private S_PageState[] pageStates = new S_PageState[2];

    public S_PageState getPageState(int index)
    {
        if (pageStates[index] == null) pageStates[index] = new S_PageState();
        return pageStates[index];
    }

    private void Awake()
    {
        outline = GetComponent<Outline>();
    }
    public void Interact(GameObject player)
    {
        player.GetComponent<S_PickDrop>().PickUpBook(this.GetComponent<S_BookInstance>());
    }

    public void setHighlight(bool value)
    {
        if (outline != null) outline.enabled = value;
    }

    public void setBookData(SO_Book _bookData) { bookData = _bookData; }

}
