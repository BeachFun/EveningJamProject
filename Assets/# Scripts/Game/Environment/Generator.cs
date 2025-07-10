using Core.Gameplay;
using System.Collections;
using UnityEngine;
using R3;

namespace Gameplay
{
    [RequireComponent(typeof(AudioSource))]
    public class Generator : MonoBehaviour, IActivatable, IDeactivable
    {
        [Header("Settings")]
        [SerializeField] private AudioClip startupSound;
        [SerializeField] private AudioClip loopSound;

        [SerializeField] private float crossfadeTime = 0.5f;

        private AudioSource audioSource;
        private bool isStarted;

        private ReactiveProperty<bool> state = new();

        public ReadOnlyReactiveProperty<bool> State => state.ToReadOnlyReactiveProperty();


        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            audioSource.loop = false;
        }

        [ContextMenu("Включить генератор")]
        public void Activate()
        {
            if (isStarted) return;

            audioSource.clip = startupSound;
            audioSource.Play();

            StartCoroutine(TransitionToLoopSound());
            isStarted = true;

            state.Value = true;
        }

        [ContextMenu("Выключить генератор")]
        public void Deactivate()
        {
            state.Value = false;
            audioSource.Stop();
        }

        private IEnumerator TransitionToLoopSound()
        {
            // Ждём окончания звука запуска минус время кроссфейда
            float waitTime = startupSound.length - crossfadeTime;
            yield return new WaitForSeconds(waitTime > 0 ? waitTime : 0);

            // Плавный переход на зацикленный звук
            float timer = 0;
            float startVolume = audioSource.volume;
            audioSource.volume = 0;

            // Начинаем проигрывать зацикленный звук
            audioSource.loop = true;
            audioSource.clip = loopSound;
            audioSource.Play();

            // Плавно восстанавливаем громкость
            while (timer < crossfadeTime)
            {
                timer += Time.deltaTime;
                audioSource.volume = Mathf.Lerp(0, startVolume, timer / crossfadeTime);
                yield return null;
            }
        }
    }
}
