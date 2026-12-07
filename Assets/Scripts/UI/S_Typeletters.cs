using System.Collections;
using System.Xml.Linq;
using TMPro;
using UnityEngine;

public class S_Typeletters : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    public bool ended = false;

    public void Play()
    {
        ended = false;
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
    }
}
