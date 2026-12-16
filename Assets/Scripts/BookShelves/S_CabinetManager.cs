
using UnityEngine;
using System.Collections.Generic;

public class S_CabinetManager : MonoBehaviour
{

    [SerializeField] private GameObject TargetMarker;
    public List<GameObject> cabinets;
    public void outlineCabinets()
    {
        foreach (GameObject cab in cabinets)
        {
            cab.GetComponent<Outline>().enabled = true;
        }
        TargetMarker.GetComponent<S_TargetMarker>().target = cabinets[1].transform;
        TargetMarker.SetActive(true);
    }

    // diske outline
    public void disOutlineCabinets()
    {
        foreach (GameObject cab in cabinets)
        {
            cab.GetComponent<Outline>().enabled = false;
        }
        TargetMarker.SetActive(false);
    }
}
