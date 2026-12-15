using UnityEngine;
using UnityEngine.UI;
public class S_PageAnimator : MonoBehaviour
{
    [SerializeField] private GameObject burnBookNote;
    [SerializeField] private GameObject rebellionNote;

    [SerializeField] private Button strikeButton;
    [SerializeField] private Button sealButton;

    public S_CabinetManager cabinetManager;

    private void OnEnable()
    {
        if(GameManager.instance.isTutorial && S_BookManager.instance.getTopBook().bookData.ID == 3) // third book 
        {
            burnBookNote.SetActive(true);
            strikeButton.enabled = false;
            sealButton.enabled = false;
        }

        // CHANGE DAY TO 2
        if (GameManager.instance.day == 2 && S_BookManager.instance.getTopBook().bookData.ID == 3) // third book 
        {
            Debug.Log(GameManager.instance.day);
            rebellionNote.SetActive(true);
            strikeButton.enabled = false;
            sealButton.enabled = false;
            cabinetManager.outlineCabinets();
        }
    }

    private void OnDisable()

    {
        rebellionNote.SetActive(false);
        burnBookNote.SetActive(false);
        strikeButton.enabled = true;
        sealButton.enabled = true;
    }
}
