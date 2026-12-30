using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private const string masterVol = "MasterVolume";
    private const string musicVol = "MusicVolume";
    private const string SFXVol = "SFXVolume";

    private void Start()
    {
        SetupSlider(masterSlider, masterVol);
        SetupSlider(musicSlider, musicVol);
        SetupSlider(sfxSlider, SFXVol);
    }

    private void SetupSlider(Slider slider, string parameter)
    {
        slider.minValue = 0.0001f;
        slider.maxValue = 1f;
        slider.value = PlayerPrefs.GetFloat(parameter, 1f);

        SetVolume(parameter, slider.value);
        slider.onValueChanged.AddListener(value => SetVolume(parameter, value));
    }

    private void SetVolume(string parameter, float value)
    {
        audioMixer.SetFloat(parameter, Mathf.Log10(value) * 20f); // slider to decibels
        PlayerPrefs.SetFloat(parameter, value);
    }
}
