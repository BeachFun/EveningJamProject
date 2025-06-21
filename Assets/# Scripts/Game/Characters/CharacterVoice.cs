using UnityEngine;
using System.Collections;
using Zenject;
using Game;
using R3;

[RequireComponent(typeof(AudioSource))]
public class CharacterVoice : ICharacterComponent
{
    [SerializeField] private AudioClip[] _mumbles;
    [SerializeField] private AudioClip[] _phrases;
    private AudioClip RandSound
    {
        get
        {
            AudioClip[] sounds = State switch
            {
                VoiceState.Mumbling => _mumbles,
                VoiceState.Speaking => _phrases,
                _ => _mumbles
            };
            return sounds[Random.Range(0, sounds.Length)];
        }
    }

    [Inject] private AuditorySensor auditorySensor;
    [SerializeField] private VoiceState _state;
    public VoiceState State { get { return _state; } set { _state = value; } }

    private AudioSource _audioSource;
    [SerializeField] private float _minPause;
    [SerializeField] private float _maxPause;
    private float _checkInterval;
    private float nextVoiceTime;

    private Coroutine _voiceRoutine;

    [SerializeField] private bool _isActive;
    public bool IsActive 
    {
        get { return _isActive; }
        set
        {
            _isActive = value;
            if (value) _voiceRoutine = StartCoroutine(VoiceRoutine());
            else if (_voiceRoutine != null) StopCoroutine(_voiceRoutine);
        }
    }
    void Awake()
    {
        _audioSource = GetComponent<AudioSource>();

        GameServicesInstaller.DiContainer.Inject(this);
        auditorySensor.State.Subscribe(
            state => SetState(state)
        ).AddTo(this);
    }

    void Start()
    {
        _checkInterval = _minPause;
        CalculateNextVoiceTime(Time.time);
        if (_isActive) StartCoroutine(VoiceRoutine());
    }

    IEnumerator VoiceRoutine()
    {
        while (true)
        {
            if (ComponentState.CurrentValue == global::ComponentState.Activate &&
                (Time.time >= nextVoiceTime && !_audioSource.isPlaying))
            {
                _audioSource.clip = RandSound;
                _audioSource.Play();
                CalculateNextVoiceTime(Time.time + _audioSource.clip.length);
            }
            yield return new WaitForSeconds(_checkInterval);
        }
    }

    private void CalculateNextVoiceTime(float currentTime)
    {
        nextVoiceTime = currentTime + Random.Range(_minPause, _maxPause);
    }

    private void SetState(AuditorySensorState state)
    {
        State = state switch
        {
            AuditorySensorState.Heared => VoiceState.Speaking,
            _ => VoiceState.Mumbling
        };
    }

    public enum VoiceState
    {
        Mumbling,
        Speaking
    }
}