using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class S_WB_HUD : MonoBehaviour
{
    [SerializeField] private S_BookAnimatorController book;
    [SerializeField] private GameObject rulesnfoPanel;

    // PAGES
    [SerializeField] private GameObject passPage;
    [SerializeField] private GameObject backPage;
    [SerializeField] private GameObject page1;
    [SerializeField] private GameObject page2;

    [SerializeField] private GameObject PagePanel;
    [SerializeField] private GameObject BookInfoPanel;
    [SerializeField] private GameObject RulesPanel;

    [SerializeField] private TextMeshProUGUI testText;

    public bool leftPageClicked = false;
    private Animator anim;

    // SOUND
    [SerializeField] private AudioClip pageSound;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        passPage.SetActive(true);
        backPage.SetActive(false);
        leftPageClicked = false;
    }

    public void onPassPageClick()
    {
        Debug.Log("opening book");

        book.GetComponent<Animator>().SetTrigger("open");
        book.GetComponent<Animator>().ResetTrigger("close");
        if(S_AudioManager.instance != null) S_AudioManager.instance.playAudioSound(pageSound, .8f);
        backPage.SetActive(true);
        passPage.SetActive(false);

        page1.SetActive(true);
        //book.gameObject.GetComponent<Outline>().enabled = true;
        //page2.SetActive(true);
    }

    public void onBackPageClick()
    {
        passPage.SetActive(true);
        backPage.SetActive(false);
        book.GetComponent<Animator>().SetTrigger("close");
        book.GetComponent<Animator>().ResetTrigger("open");
        if(S_AudioManager.instance != null) S_AudioManager.instance.playAudioSound(pageSound, .8f);

        //book.gameObject.GetComponent<Outline>().enabled = false;
        page1.SetActive(false);
        page2.SetActive(false);
    }

    public void onInfoClick() {
        rulesnfoPanel.SetActive(true);
    }


    // PAGE CLICK
    public void pageClick(int index, string text)
    {
        Debug.Log("pageclick!!");
        PagePanel.SetActive(true);
        BookInfoPanel.SetActive(true);
        //RulesPanel.SetActive(true);

        S_BookInstance topBook = S_BookManager.instance.getTopBook();
        PagePanel.GetComponent<S_Page>().initText(text, topBook.getPageState(index));
    }


    public void onPageClickLeft()
    {
        if (GameManager.instance.isTutorial) leftPageClicked = true;
        S_BookInstance topBook = S_BookManager.instance.getTopBook();
        pageClick(0, topBook.bookData.page1);
    }

    public void onPageClickRight()
    {
        if (GameManager.instance.isTutorial && !leftPageClicked) return;
        S_BookInstance topBook = S_BookManager.instance.getTopBook();
        pageClick(1, topBook.bookData.page2);
    }

    public void hidePage()
    {
        PagePanel.SetActive(false);
        BookInfoPanel.SetActive(false);
        //RulesPanel.SetActive(false);
    }
    
}
