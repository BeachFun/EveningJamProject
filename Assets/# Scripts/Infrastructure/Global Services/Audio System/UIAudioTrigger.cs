using Infrastructure;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

public class UIAudioTrigger : MonoBehaviour, IPointerClickHandler
{
    [Header("Settings")]
    [SerializeField] private SoundEffectUI effect;

    [Inject] private AudioService service;

    public void OnPointerClick(PointerEventData eventData)
    {
        service.PlayEffectUI(effect);
    }
}
