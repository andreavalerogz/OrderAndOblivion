using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;

public class S_AudioManager : MonoBehaviour
{
    public static S_AudioManager instance;

    private AudioSource audiosource;
    private void Awake()
    {
        if (instance != null && instance != this) { 
            Destroy(gameObject); 
            return; 
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        audiosource = GetComponent<AudioSource>();
    }

    public void playAudioSound(AudioClip sound, float volume)
    {
        float pitchRange = Random.Range(0.8f, 1.3f);
        audiosource.pitch = pitchRange;
        audiosource.PlayOneShot(sound, volume);
    }

    [SerializeField] private AudioMixer mixer;

    private void Start()   
    {
        S_PlayerSettings.applySetting(mixer);
    }
}
