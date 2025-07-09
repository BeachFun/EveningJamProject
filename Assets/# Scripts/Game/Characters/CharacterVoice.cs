using Gameplay;
using System.Collections;
using UnityEngine;
using Zenject;
using R3;
using Cysharp.Threading.Tasks;

[RequireComponent(typeof(AudioSource))]
public class CharacterVoice : CharacterComponent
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
    public VoiceState State { get => _state; set => _state = value; }

    private AudioSource _audioSource;
    [SerializeField] private float _minPause;
    [SerializeField] private float _maxPause;
    private float _checkInterval;
    private float nextVoiceTime;

    private WaitForSeconds _delay;

    [SerializeField] private bool _isActive;

    public bool IsActive 
    {
        get => _isActive;
        set => _isActive = value;
    }


    protected override void Awake()
    {
        base.Awake();

        _audioSource = GetComponent<AudioSource>();

        GameServicesInstaller.DiContainer.Inject(this);

        _checkInterval = _minPause;
        _delay = new WaitForSeconds(_checkInterval);

        auditorySensor.State
            .Subscribe(state => SetState(state))
            .AddTo(this);

        this.ComponentState
            .Subscribe(state => _isActive = state == LifeState.Activated)
            .AddTo(this);
    }

    private void Start()
    {
        CalculateNextVoiceTime(Time.time);

        StartCoroutine(VoiceRoutine());
    }

    private IEnumerator VoiceRoutine()
    {
        while (true)
        {
            if (_isActive && (Time.time >= nextVoiceTime && !_audioSource.isPlaying))
            {
                _audioSource.clip = RandSound;
                _audioSource.Play();
                CalculateNextVoiceTime(Time.time + _audioSource.clip.length);
            }

            yield return _delay;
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