using UnityEngine;
using Zenject;
using R3;
using UnityEngine.Audio;

namespace Gameplay
{
    public class AuditorySkill : SensorSkill
    {
        [Inject] private AuditorySensor sensor;
        [Inject] private AudioMixer mixer;

        private void Awake()
        {
            GameManagersInstaller.DiContainer.Inject(this); // TODO: заделать дыру
        }

        private void Start()
        {
            sensor.State
                .Subscribe(x => SensorStateUpdateHandler())
                .AddTo(this);

            if (sensor.State.CurrentValue == AuditorySensorState.Heared)
                Activate();
            else
                Deactivate();
        }


        public override void Activate()
        {
            base.Activate();

            UpdateAuditoryMixer(1f); // 100%
            UpdateVoiceMixer(1f); // 100%
        }

        public override void Deactivate()
        {
            base.Deactivate();

            UpdateAuditoryMixer(0.2f); // 20%
            UpdateVoiceMixer(0.05f); // 20%
        }

        protected override void SensorStateUpdateHandler()
        {
            switch (sensor.State.CurrentValue)
            {
                case AuditorySensorState.Heared:
                    Activate();
                    break;

                default: Deactivate(); break;
            }
        }

        private void UpdateAuditoryMixer(float value) =>
            mixer.SetFloat("AuditoryVolume", ToLinear(value));

        private void UpdateVoiceMixer(float value) =>
            mixer.SetFloat("NPCVoiceVolume", ToLinear(value));

        private float ToLinear(float volume) => Mathf.Approximately(volume, 0f) ? -80f : 20f * Mathf.Log10(volume);
    }
}
