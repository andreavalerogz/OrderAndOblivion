using Unity.VisualScripting;
using UnityEngine;

public class S_UISounds : MonoBehaviour
{
    [SerializeField] private AudioSource audiosource;

    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private AudioClip clickSound;


    public void playHover()
    {
        playSound(hoverSound, 5f);
    }

    public void playClick()
    {
        playSound(clickSound, .8f);
    }

    void playSound(AudioClip sound, float volume) {
        audiosource.PlayOneShot(sound, volume);
    }
}
