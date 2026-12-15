using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static GameManager;

public class S_GameOver : MonoBehaviour
{
    bool nextPressed() => S_PlayerInputActions.instance.inputs.UI.Next.WasPressedThisFrame();


    Animator anim;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    public void show(GAMEOVER_REASON reason)
    {
        switch (reason)
        {
            case GAMEOVER_REASON.Arrested: 
                anim.SetTrigger("arrested"); 
                break;
            case GAMEOVER_REASON.Oblivion: 
                anim.SetTrigger("oblivion"); 
                break;
            case GAMEOVER_REASON.Revolution: 
                anim.SetTrigger("revolution"); 
                break;
        }
        StartCoroutine(gameOverSequence());
    }

    IEnumerator gameOverSequence()
    {
        yield return new WaitForSeconds(2f);

        S_HUDManager.instance.fadeout();

        yield return new WaitForSeconds(1f);

        anim.SetTrigger("back");
        S_HUDManager.instance.showNewspaper();

        yield return new WaitUntil(nextPressed);
        SceneManager.LoadScene("SCN_MainMenu");
    }
}
