using Core.Gameplay;
using R3;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Generator : MonoBehaviour, IActivatable, IDeactivable
{
    [Header("Settings")]
    [SerializeField] private AudioClip startupSound;
    [SerializeField] private AudioClip loopSound;

    [SerializeField] private float crossfadeTime = 0.5f;

    private AudioSource _audioSource;
    private bool _isStarted;

    private ReactiveProperty<bool> state = new();

    public ReadOnlyReactiveProperty<bool> State => state.ToReadOnlyReactiveProperty();


    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.loop = false;
    }

    [ContextMenu("Включить генератор")]
    public void Activate()
    {
        if (_isStarted) return;

        _audioSource.clip = startupSound;
        _audioSource.Play();

        StartCoroutine(TransitionToLoopSound());
        _isStarted = true;

        state.Value = true;
    }

    [ContextMenu("Выключить генератор")]
    public void Deactivate()
    {
        state.Value = false;
        _audioSource.Stop();
    }

    private IEnumerator TransitionToLoopSound()
    {
        // Ждём окончания звука запуска минус время кроссфейда
        float waitTime = startupSound.length - crossfadeTime;
        yield return new WaitForSeconds(waitTime > 0 ? waitTime : 0);

        // Плавный переход на зацикленный звук
        float timer = 0;
        float startVolume = _audioSource.volume;
        _audioSource.volume = 0;

        // Начинаем проигрывать зацикленный звук
        _audioSource.loop = true;
        _audioSource.clip = loopSound;
        _audioSource.Play();

        // Плавно восстанавливаем громкость
        while (timer < crossfadeTime)
        {
            timer += Time.deltaTime;
            _audioSource.volume = Mathf.Lerp(0, startVolume, timer / crossfadeTime);
            yield return null;
        }
    }
}
