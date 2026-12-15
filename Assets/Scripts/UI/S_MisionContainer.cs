using TMPro;
using UnityEngine;

public class S_MisionContainer : MonoBehaviour
{
    Animator anim;

    [SerializeField] private TextMeshProUGUI TitleMision;
    [SerializeField] private TextMeshProUGUI dayMisions;

    private void Start()
    {
        GameManager.instance.onDayStarted += updateMision;
        updateMision(0);
    }


    private void updateMision(int day)
    {
        dayMisions.text = "\n";
        if (GameManager.instance.isTutorial)
        {
            TitleMision.text = "First Day";
            dayMisions.text += "- Modify books <i>(if necessary)</i>" + "\n" + "- Shelve the books by category" + "\n";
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

}
