using Core.Presentation;
using Presentation.Elements;
using UnityEngine;
using UnityEngine.Serialization;
using TMPro;

namespace Presentation.Screens
{
    /// <summary>
    /// Отвечает за отображение пользовательского интерфейса экрана загрузки
    /// </summary>
    /// <remarks>
    /// Является самодостаточным. Можно использовать другими классами.
    /// </remarks>
    public class LoadingScreen : ScreenBase, IDataUpdatable<float>
    {
        [Header("Settings")]
        [FormerlySerializedAs("ConfirmLabel")]
        [SerializeField] private string сonfirmLabel;
        [Header("Bindings")]
        [SerializeField] private GameObject progressLogo;
        [SerializeField] private ProgressBar progressBar;
        [SerializeField] private TMP_Text textNeedConfirm;

        protected override void Awake()
        {
            base.Awake();
            textNeedConfirm?.SetText(сonfirmLabel);
        }

        private void Start()
        {
            progressBar?.Refresh();

            progressLogo?.gameObject.SetActive(true);
            textNeedConfirm?.gameObject.SetActive(false);
        }

        private void OnEnable() => ShowConfirmLabel(false);
        private void OnDisable() => ShowConfirmLabel(false);

        public void UpdateData(float data)
        {
            progressBar?.UpdateData(data);
        }

        /// <summary>
        /// Переключение бара загрузки на надпись о подтверждении
        /// </summary>
        public void ShowConfirmLabel(bool isShow)
        {
            progressLogo?.gameObject.SetActive(!isShow);
            textNeedConfirm?.gameObject.SetActive(isShow);
        }
    }
}
