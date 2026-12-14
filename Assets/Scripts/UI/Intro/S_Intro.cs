using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class S_Intro : MonoBehaviour
{
    private Animator anim;
    private S_Typeletters typeletters;
    private bool isFading = false;

    private void Start()
    {
        anim = GetComponent<Animator>();
        typeletters = GetComponent<S_Typeletters>();
    }

    private void Update()
    {
        if (isFading) return;

        if (S_PlayerInputActions.instance.inputs.UI.Next.WasPressedThisFrame() || typeletters.ended)
        {
            isFading = true;
            anim.SetTrigger("fadeout");
        }
    }

    public void loadScene() {
        anim.ResetTrigger("fadeout");
        anim.SetTrigger("loading");

        StartCoroutine(LoadYourAsyncScene());
    }


    // thnks Unity Documentation i love you (sometimes)
    IEnumerator LoadYourAsyncScene()
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);

        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }
}
