using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class S_SettingsMenu : MonoBehaviour
{
    [SerializeField] private AudioMixer aMixer;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void OnEnable()
    {
        musicSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(S_PlayerSettings.MUSIC_KEY, 0.8f));
        sfxSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(S_PlayerSettings.SFX_KEY, 0.8f));
        musicSlider.onValueChanged.AddListener(OnMusicChanged);
        sfxSlider.onValueChanged.AddListener(OnSfxChanged);
    }

    private void OnDisable()
    {
        musicSlider.onValueChanged.RemoveListener(OnMusicChanged);
        sfxSlider.onValueChanged.RemoveListener(OnSfxChanged);
        PlayerPrefs.Save();
    }
    private void OnMusicChanged(float value)
    {
        S_PlayerSettings.SetVolume(aMixer, S_PlayerSettings.MUSIC_KEY, value);
        PlayerPrefs.SetFloat(S_PlayerSettings.MUSIC_KEY, value);
    }

    private void OnSfxChanged(float value)
    {
        S_PlayerSettings.SetVolume(aMixer, S_PlayerSettings.SFX_KEY, value);
        PlayerPrefs.SetFloat(S_PlayerSettings.SFX_KEY, value);
    }

}
