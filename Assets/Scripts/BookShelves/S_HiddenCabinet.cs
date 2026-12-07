using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class S_HiddenCabinet : MonoBehaviour, I_Interact
{
    public static S_HiddenCabinet instance;

    [SerializeField] private GameObject hiddenCabinet;

    private void Awake()
    {
        instance = this;
    }

    public bool isOpen = true;
    public void Interact(GameObject player)
    {
        isOpen = !isOpen;
        Debug.Log("Hidden cabinet open: " + isOpen);
    }
}
