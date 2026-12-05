using UnityEngine;

public class S_BookInstance : MonoBehaviour, I_Interact, I_Highlight
{
    public SO_Book bookData;
    Outline outline;
    public bool isModified = false;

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
