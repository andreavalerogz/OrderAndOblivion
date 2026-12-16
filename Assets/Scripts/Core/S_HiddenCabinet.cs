using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class S_HiddenCabinet : MonoBehaviour, I_Highlight, I_Interact
{
    //animator
    Animator anim;
    public bool isOpen = false;
    private bool isBusy = false; //flag

    public event Action onStateChanged;

    [SerializeField] private float duration;

    [SerializeField] private S_BookSlot bookSlot;
    [SerializeField] private S_BookSlot bookSlot2;
    private void Start()
    {
        outline = GetComponent<Outline>();
        anim = GetComponent<Animator>();
    }

    //INTERACT
    public void Interact(GameObject player)
    {
        if (isBusy) return;
        if(isOpen && S_BookManager.instance.getTopBook() != null && bookSlot.isFree ||
            isOpen && S_BookManager.instance.getTopBook() != null && bookSlot2.isFree)
        {
            if(bookSlot.isFree) bookSlot.Interact(player);
            else bookSlot2.Interact(player);
        }
        else StartCoroutine(Toggle());
    }


    // HIGHLIGHT
    private Outline outline;

    public void setHighlight(bool value)
    {
        if (outline != null) outline.enabled = value;
    }

    IEnumerator Toggle()
    {
        isBusy = true;

        if (isOpen) anim.SetTrigger("close");
        else anim.SetTrigger("open");

        isOpen = !isOpen;
        onStateChanged?.Invoke();

        // animación (Animator, lerp, DOTween...)
        yield return new WaitForSeconds(duration);

        isBusy = false;
    }
}
