using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class S_RulesList : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    private void Start()
    {
        if (GameManager.instance.currentWorkDay == null || GameManager.instance.currentWorkDay.rulesInWorkDay.Count <= 0) return;
        foreach (string rule in GameManager.instance.currentWorkDay.rulesInWorkDay)
        {
            text.text += "- " + rule + "\n";
        }
    }
}
