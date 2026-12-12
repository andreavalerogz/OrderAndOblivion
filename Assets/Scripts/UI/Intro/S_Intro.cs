using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class S_Intro : MonoBehaviour
{
    private Animator anim;
    private S_Typeletters typeletters;

    private void Start()
    {
        anim = GetComponent<Animator>();
        typeletters = GetComponent<S_Typeletters>();
    }

    private void Update()
    {
        if(S_PlayerInputActions.instance.inputs.UI.Next.WasPressedThisFrame() || typeletters.ended)
        {
            anim.SetTrigger("fadeout");
        }
    }

    public void loadScene() { SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); }
}
