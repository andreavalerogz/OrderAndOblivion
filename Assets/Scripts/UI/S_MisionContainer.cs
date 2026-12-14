using TMPro;
using UnityEngine;

public class S_MisionContainer : MonoBehaviour
{
    Animator anim;
    public bool isOpen = true;

    [SerializeField] private TextMeshProUGUI TitleMision;
    [SerializeField] private TextMeshProUGUI dayMisions;

    private void Start()
    {
        GameManager.instance.onDayStarted += updateMision;
        anim = GetComponent<Animator>();
    }

    public void toggle()
    {
        if(isOpen)
        {
            anim.SetTrigger("close");
            anim.ResetTrigger("open");
        }
        else
        {
            anim.SetTrigger("open");
            anim.ResetTrigger("close");
        }
        isOpen = !isOpen;

    }


    private void updateMision(int day)
    {
        dayMisions.text = "\n";
        if (GameManager.instance.isTutorial)
        {
            TitleMision.text = "First Day";
            dayMisions.text += "- Modify books <i>(if necessary)</i>" + "\n";
            dayMisions.text += "- Shelve the books by category" + "\n"; 
        }
        else
        {
            TitleMision.text = "Day Rules";
            if (GameManager.instance.currentWorkDay == null || GameManager.instance.currentWorkDay.rulesInWorkDay.Count <= 0) return;
            foreach (string rule in GameManager.instance.currentWorkDay.rulesInWorkDay)
            {
                dayMisions.text += "- " + rule + "\n";
            }
        }
    }

    private void Update()
    {
        if (S_PlayerInputActions.instance.inputs.Player.Misions.WasPressedThisFrame()) toggle();
    }
}
