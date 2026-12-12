using System.Collections;
using System.Xml.Linq;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class S_Typeletters : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI text;
    public bool ended = false;
    [SerializeField] private AudioClip typeSound;
    private AudioSource audio;

    public bool hasSound = true;
    private void Start()
    {
        audio = GetComponent<AudioSource>();
    }
    public void Play()
    {
        ended = false;
        if(hasSound && audio != null) audio.PlayOneShot(typeSound);
        StartCoroutine(writeLine(text.text));
    }

    IEnumerator writeLine(string line)
    {
        text.text = "";
        foreach (char letter in line)
        {
            text.text += letter;
            yield return new WaitForSecondsRealtime(0.08f);
        }
        ended = true;
        audio.Stop();
    }


}
