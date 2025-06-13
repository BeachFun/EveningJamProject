using Game;
using UnityEngine;
using Zenject;
using R3;
using UnityEngine.Audio;

public class AuditorySkill : SensorSkill
{
    [Inject] private AuditorySensor sensor;
    [Inject] private AudioMixer mixer;

    private void Awake()
    {
        sensor.State
            .Subscribe(x => OnSensorStateUpdate())
            .AddTo(this);
    }

    private void Start()
    {
        Activate();
    }

    public override void Activate()
    {
        base.Activate();

        if (sensor.State.CurrentValue == AuditorySensorState.Heared)
        {
            UpdateAuditoryMixer(0.6f); // 60%
            UpdateVoiceMixer(0.5f); // 50%
        }
        else
        {
            UpdateAuditoryMixer(1f); // 100%
            UpdateVoiceMixer(1f); // 100%
        }
    }

    public override void Deactivate()
    {
        base.Deactivate();

        UpdateAuditoryMixer(0.2f); // 20%
        UpdateVoiceMixer(0.05f); // 5%
    }

    protected override void OnSensorStateUpdate()
    {
        switch (sensor.State.CurrentValue)
        {
            case AuditorySensorState.Deaf:
                Activate();
                break;
            case AuditorySensorState.Heared:
                Activate();
                break;

            default: Deactivate(); break;
        }
    }

    private void UpdateAuditoryMixer(float value) =>
        mixer.SetFloat("AuditoryVolume", ToLinear(value));

    private void UpdateVoiceMixer(float value) =>
        mixer.SetFloat("VoiceVolume", ToLinear(value));

    private float ToLinear(float volume) => Mathf.Approximately(volume, 0f) ? -80f : 20f * Mathf.Log10(volume);
}