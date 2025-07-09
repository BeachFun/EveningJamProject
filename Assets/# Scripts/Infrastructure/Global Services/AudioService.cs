using Core;
using UnityEngine;

namespace Infrastructure
{
    /// <summary>
    /// Сервис для GUI-аудиосистемы
    /// </summary>
    /// <remarks>
    /// Следует использовать в связке с компонентом <see cref="UIAudioTrigger"/>
    /// </remarks>
    public class AudioService : ServiceBase
    {
        [Header("Settings")]
        [SerializeField] private AudioClip selectClip;
        [SerializeField] private AudioClip backClip;
        [Header("Bindings")]
        [SerializeField] private AudioSource audioSourceUI;

        private SoundEffectUI currentEffectUI;


        #region [Методы] Инициализация и запуск

        public override void Startup()
        {
            audioSourceUI.playOnAwake = false;
            audioSourceUI.loop = false;

            this.status.Value = LifecycleState.Started;
        }

        #endregion


        public void PlayEffectUI(SoundEffectUI effect)
        {
            if (currentEffectUI != effect)
            {
                audioSourceUI.clip = effect switch
                {
                    SoundEffectUI.Select => selectClip,
                    SoundEffectUI.Back => backClip,
                    _ => null
                };
                currentEffectUI = effect;
            }

            audioSourceUI.Play();
        }
    }

    public enum SoundEffectUI
    {
        None,
        Select,
        Back
    }
}