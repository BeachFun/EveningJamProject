using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

namespace Infrastructure
{
    /// <summary>
    /// Компонент для элементов GUI, реализующий звуки по нажатию
    /// </summary>
    /// <remarks>
    /// Чтобы использовать, нужно просто прикрепить к любому UI-кнопке
    /// и настроить тип звука через инспектор
    /// Зависит от <see cref="AudioService"/>
    /// </remarks>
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
}
