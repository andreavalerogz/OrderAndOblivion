using UnityEngine;
using UnityEngine.Audio;

public class S_PlayerSettings 
{
    public const string MUSIC_KEY = "Music";
    public const string SFX_KEY = "SFX";
    public const string SENS_KEY = "Sens";
    // sets volume (music or sfx)
    public static void SetVolume(AudioMixer audiomixer, string what, float value)
    {
        float convertDecibels = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f; // the log thing i searched it bc we needed to convert the value to decibels :)
        audiomixer.SetFloat(what, convertDecibels);
    }

    // applies the setting + playerprefs for persistence
    public static void applySetting(AudioMixer audiomixer)
    {
        SetVolume(audiomixer, MUSIC_KEY, PlayerPrefs.GetFloat(MUSIC_KEY, 0.8f));
        SetVolume(audiomixer, SFX_KEY, PlayerPrefs.GetFloat(SFX_KEY, 0.8f));
    }
}
