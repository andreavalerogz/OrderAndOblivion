using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class S_Tutorial : MonoBehaviour
{
    public static S_Tutorial instance;

    private void Awake()
    {
        instance = this;
    }

    [SerializeField] private GameObject workBenchOB;
    [SerializeField] private GameObject shelveCookbook;
    [SerializeField] private GameObject shelveHistory;

    public void OutlineObject(S_BookInstance book, string gameobject, bool value)
    {
        // if (gameobject != "workbench") book.isModified = true;
        GameObject target;

        switch (gameobject)
        {
            case "workbench":
                target = workBenchOB;
                break;
            case "cookbooks":
                target = shelveCookbook;
                break;
            case "history":
                target = shelveHistory;
                break;
            default:
                target = workBenchOB;
                break;
        }
        if(value) S_TargetMarker.instance.target = target.transform;

        if (target.GetComponent<Outline>() == null) return;
        target.GetComponent<Outline>().enabled = value;
    }

    public List<GameObject> tutorialGO = new List<GameObject>();
    public void disableTutorialGO()
    {
        foreach (GameObject go in tutorialGO)
        {
            go.SetActive(false);
        }
    }

}
