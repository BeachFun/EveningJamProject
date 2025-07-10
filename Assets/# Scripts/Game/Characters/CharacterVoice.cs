using System.Collections;
using UnityEngine;
using Zenject;
using R3;
using Cysharp.Threading.Tasks;

namespace Gameplay
{
    [RequireComponent(typeof(AudioSource))]
    public class CharacterVoice : CharacterComponent
    {
        [SerializeField] private AudioClip[] mumbles;
        [SerializeField] private AudioClip[] phrases;
        [SerializeField] private VoiceState state;
        [SerializeField] private float minPause;
        [SerializeField] private float maxPause;
        [SerializeField] private bool isActive;

        [Inject] private AuditorySensor auditorySensor;

        private AudioSource _audioSource;
        private float _checkInterval;
        private float nextVoiceTime;
        private WaitForSeconds _delay;

        private AudioClip RandSound
        {
            get
            {
                AudioClip[] sounds = State switch
                {
                    VoiceState.Mumbling => mumbles,
                    VoiceState.Speaking => phrases,
                    _ => mumbles
                };
                return sounds[Random.Range(0, sounds.Length)];
            }
        }
        public bool IsActive
        {
            get => isActive;
            set => isActive = value;
        }
        public VoiceState State
        {
            get => state;
            set => state = value;
        }


        protected override void Awake()
        {
            base.Awake();

            _audioSource = GetComponent<AudioSource>();

            GameServicesInstaller.DiContainer.Inject(this);

            _checkInterval = minPause;
            _delay = new WaitForSeconds(_checkInterval);

            auditorySensor.State
                .Subscribe(state => SetState(state))
                .AddTo(this);

            this.ComponentState
                .Subscribe(state => isActive = state == LifeState.Activated)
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
                if (isActive && (Time.time >= nextVoiceTime && !_audioSource.isPlaying))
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
            nextVoiceTime = currentTime + Random.Range(minPause, maxPause);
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
}
