using Infrastructure;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Presentation.Screens
{
    /// <summary>
    /// Отвечает за отображение пользовательского интерфейса экрана настроек игры
    /// </summary>
    /// <remarks>
    /// Является самодостаточным. Можно использовать другими классами.
    /// Зависит от <see cref="SettingService"/>
    /// </remarks>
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
            sliderMaster.value = service.MasterVolume.Value;
            sliderMusic.value = service.MusicVolume.Value;
            sliderSFX.value = service.SFXVolume.Value;
            sliderVoice.value = service.VoiceVolume.Value;
        }

        private void OnMasterChanged(float volume) => service.MasterVolume.Value = volume;
        private void OnMusicChanged(float volume) => service.MusicVolume.Value = volume;
        private void OnSFXChanged(float volume) => service.SFXVolume.Value = volume;
        private void OnVoiceChanged(float volume) => service.VoiceVolume.Value = volume;
    }
}
