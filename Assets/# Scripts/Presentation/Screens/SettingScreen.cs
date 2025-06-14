using Infrastructure;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class SettingScreen : ScreenBase
{
    [Header("Bindings")]
    [SerializeField] private Slider sliderMaster;
    [SerializeField] private Slider sliderMusic;
    [SerializeField] private Slider sliderSFX;
    [SerializeField] private Slider sliderVoice;

    [Inject] private SettingService service;

    protected override void Awake()
    {
        base.Awake();

        sliderMaster?.onValueChanged.AddListener(OnMasterChanged);
        sliderMusic?.onValueChanged.AddListener(OnMusicChanged);
        sliderSFX?.onValueChanged.AddListener(OnSFXChanged);
        sliderVoice?.onValueChanged.AddListener(OnVoiceChanged);
    }

    private void OnEnable()
    {
        sliderMusic.value = service.MusicVolume.Value;
        sliderSFX.value = service.SFXVolume.Value;
    }


    private void OnMasterChanged(float volume) => service.MasterVolume.Value = volume;
    private void OnMusicChanged(float volume) => service.MusicVolume.Value = volume;
    private void OnSFXChanged(float volume) => service.SFXVolume.Value = volume;
    private void OnVoiceChanged(float volume) => service.VoiceVolume.Value = volume;
}
