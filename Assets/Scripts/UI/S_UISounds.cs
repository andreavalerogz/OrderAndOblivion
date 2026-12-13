using Unity.VisualScripting;
using UnityEngine;

public class S_UISounds : MonoBehaviour
{
    [SerializeField] private AudioSource audiosource;

    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private AudioClip clickSound;


    public void playHover()
    {
        playSound(hoverSound, .8f);
    }

    public void playClick()
    {
        playSound(clickSound, .1f);
    }

    void playSound(AudioClip sound, float volume) {
        audiosource.PlayOneShot(sound, volume);
    }
}
