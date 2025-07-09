using Core;
using UnityEngine;
using UnityEngine.Audio;
using Zenject;
using R3;

namespace Infrastructure
{
    /// <summary>
    /// Сервис для настройки игры с возможностью чтения настроек
    /// </summary>
    public class SettingService : ServiceBase
    {
        [Header("Audio Settings")]
        [SerializeField] private ReactiveProperty<float> _volumeMaster = new(1f);
        [SerializeField] private ReactiveProperty<float> _volumeMusic = new(1f);
        [SerializeField] private ReactiveProperty<float> _volumeSFX = new(1f);
        [SerializeField] private ReactiveProperty<float> _volumeVoice = new(1f);

        [Inject] private AudioMixer _mixer;

        public ReactiveProperty<float> MasterVolume => _volumeMaster;
        public ReactiveProperty<float> MusicVolume => _volumeMusic;
        public ReactiveProperty<float> SFXVolume => _volumeSFX;
        public ReactiveProperty<float> VoiceVolume => _volumeVoice;


        #region [Методы] Инициализация и запуск

        public override void Startup()
        {
            MasterVolume
                .Subscribe(x => VolumeUpdatedHandler("MasterVolume", "MasterVolume", x))
                .AddTo(this);

            MusicVolume
                .Subscribe(x => VolumeUpdatedHandler("MusicVolume", "MusicVolume", x))
                .AddTo(this);

            SFXVolume
                .Subscribe(x => VolumeUpdatedHandler("SFXVolume", "SFXVolume", x))
                .AddTo(this);

            VoiceVolume
                .Subscribe(x => VolumeUpdatedHandler("VoiceVolume", "VoiceVolume", x))
                .AddTo(this);

            this.status.Value = LifecycleState.Started;
        }

        #endregion


        private void Start()
        {
            _volumeMaster.OnNext(PlayerPrefs.GetFloat("MasterVolume", _volumeMaster.Value));
            _volumeMusic.OnNext(PlayerPrefs.GetFloat("MusicVolume", _volumeMusic.Value));
            _volumeSFX.OnNext(PlayerPrefs.GetFloat("SFXVolume", _volumeSFX.Value));
            _volumeVoice.OnNext(PlayerPrefs.GetFloat("SFXVolume", _volumeVoice.Value));

            print("Setting Service is Started");
        }


        private void VolumeUpdatedHandler(string mixerParameter, string prefsParameter, float value)
        {
            _mixer.SetFloat(mixerParameter, ToLinear(value));

            if (Status.CurrentValue == LifecycleState.Started)
                PlayerPrefs.SetFloat(prefsParameter, value);
        }

        private float ToLinear(float volume) => Mathf.Approximately(volume, 0f) ? -80f : 20f * Mathf.Log10(volume);
    }
}
