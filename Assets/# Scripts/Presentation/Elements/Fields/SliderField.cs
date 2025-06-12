using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Presentation
{
    public class SliderField : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField, Range(.01f, .2f)] private float creaseStep = 0.1f;
        [Header("Bindings")]
        [SerializeField] private Slider slider;
        [SerializeField] private Button buttonIncrease;
        [SerializeField] private Button buttonDecrease;
        [SerializeField] private TMP_InputField inputField;


        private void Awake()
        {
            slider.onValueChanged.AddListener(OnSliderValueChanged);
            buttonIncrease.onClick.AddListener(Increase);
            buttonDecrease.onClick.AddListener(Decrease);
            inputField.onSubmit.AddListener(OnTextInput);
        }

        private void Start()
        {
            slider.onValueChanged.Invoke(slider.value);
        }

        private void OnDestroy()
        {
            slider.onValueChanged.RemoveListener(OnSliderValueChanged);
            buttonIncrease.onClick.RemoveListener(Increase);
            buttonDecrease.onClick.RemoveListener(Decrease);
            inputField.onSubmit.RemoveListener(OnTextInput);
        }


        private void OnSliderValueChanged(float newValue)
        {
            inputField.text = FormatNumber(newValue);
        }

        private void OnTextInput(string text)
        {
            if (float.TryParse(text, out float newValue))
            {
                slider.value = newValue;
            }
            else
            {
                inputField.text = FormatNumber(slider.value);
            }
        }

        private void Increase()
        {
            slider.value += creaseStep;
        }

        private void Decrease()
        {
            slider.value -= creaseStep;
        }


        string FormatNumber(float number)
        {
            if (number % 1 == 0)
                return number.ToString();
            else
                return number.ToString("F2");
        }
    }
}
