
using UnityEngine;
using System.Collections.Generic;

public class S_CabinetManager : MonoBehaviour
{

    public List<GameObject> cabinets;
    public void outlineCabinets()
    {
        foreach (GameObject cab in cabinets)
        {
            cab.GetComponent<Outline>().enabled = true;
        }
    }

    // diske outline
    public void disOutlineCabinets()
    {
        foreach (GameObject cab in cabinets)
        {
            cab.GetComponent<Outline>().enabled = false;
        }
    }
}
