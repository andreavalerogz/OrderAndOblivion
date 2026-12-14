using UnityEngine;
using UnityEngine.UI;
public class S_PageTutorial : MonoBehaviour
{
    [SerializeField] private GameObject burnBookNote;

    [SerializeField] private Button strikeButton;
    [SerializeField] private Button sealButton;

    private void OnEnable()
    {
        if(S_BookManager.instance.getTopBook().bookData.ID == 3) // third book 
        {
            burnBookNote.SetActive(true);
            strikeButton.enabled = false;
            sealButton.enabled = false;
        }
    }

    private void OnDisable()
    {
        burnBookNote.SetActive(false);
        strikeButton.enabled = true;
        sealButton.enabled = true;
    }
}
