using UnityEngine;
using UnityEngine.UI;
public class S_PageAnimator : MonoBehaviour
{
    [SerializeField] private GameObject burnBookNote;
    [SerializeField] private GameObject rebellionNote;
    [SerializeField] private GameObject tutorialNote;
    [SerializeField] private GameObject rulesList;
    [SerializeField] private Button strikeButton;
    [SerializeField] private Button sealButton;

    public S_CabinetManager cabinetManager;

    private void OnEnable()
    {
        if(GameManager.instance.isTutorial)
        {
            if(S_BookManager.instance.getTopBook().bookData.ID == 1) // first
            {
                rebellionNote.SetActive(true);
                strikeButton.enabled = false;
                sealButton.enabled = false;
                cabinetManager.outlineCabinets();
            }
            else if (S_BookManager.instance.getTopBook().bookData.ID == 3) // third book 
            {
                burnBookNote.SetActive(true);
                strikeButton.enabled = false;
                sealButton.enabled = false;
            }
            else if (S_BookManager.instance.getTopBook().bookData.ID == 2) // second
            {
                tutorialNote.SetActive(true);
            }
            rulesList.SetActive(false);
        }
        else rulesList.SetActive(true);
    }

    private void OnDisable()
    {
        tutorialNote.SetActive(false);
        rebellionNote.SetActive(false);
        burnBookNote.SetActive(false);
        strikeButton.enabled = true;
    }
}
