using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using TMPro;
using R3;

namespace Presentation
{
    [AddComponentMenu("UI/Tabs/Tab Button")]
    public class TabButton : MonoBehaviour, IPointerClickHandler
    {
        [Header("Settings")]
        [SerializeField] private Image background;
        [SerializeField] private TMP_Text textCaption;
        [Header("Events Callbacks"), Space]
        [SerializeField] private UnityEvent onSelected;
        [SerializeField] private UnityEvent onDeselected;

        internal readonly Subject<int> OnClick = new(); // проблема инкапсуляции, но она не критичная

        public Image Background => background;
        public TMP_Text Caption => textCaption;
        public int TabIndex { get; set; }


        public void SetSelected(bool isSelected)
        {
            if (isSelected)
                onSelected.Invoke();
            else
                onDeselected.Invoke();
        }

        void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
        {
            OnClick.OnNext(TabIndex);
        }
    }
}
