using Infrastructure;
using Gameplay;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using R3;
using UnityEngine.Serialization;

namespace Presentation.Screens
{
    /// <summary>
    /// Отвечает за отображение пользовательского интерфейса экрана аркадного автомата
    /// </summary>
    /// <remarks>
    /// Является самостоятельным и включается при изменении состояния игры
    /// на <see cref="GameState.Arcade"/>.
    /// Зависит от <see cref="ArcadeManager"/> и <see cref="GameStateService"/>
    /// </remarks>
    public class ArcadeScreen : ScreenBase
    {
        [FormerlySerializedAs("_inputPanel")]
        [SerializeField] private GameObject inputPanel;
        [FormerlySerializedAs("_elementPrefab")]
        [SerializeField] private GameObject elementPrefab;
        [FormerlySerializedAs("_inputImages")]
        [SerializeField] private SerializedDictionary<Arcade.Input, Sprite> inputImages;

        private Image[] inputElementsImage;
        private RectTransform[] inputElementsRect;

        [Inject] private GameStateService gameStateService;
        [Inject] private ArcadeManager arcadeManager;

        private Arcade Arcade => arcadeManager.ActiveArcade.Value;


        protected override void Awake()
        {
            GameManagersInstaller.DiContainer.Inject(this); // TODO: заделать дыру

            base.Awake();

            arcadeManager.ActiveArcade
                .Subscribe(arcade => ConnectArcade(arcade))
                .AddTo(this);

            gameStateService.CurrentGameState
                .Subscribe(state => Show(state == GameState.Arcade))
                .AddTo(this);
        }

        void Start()
        {
            if (Arcade != null) ConnectArcade(Arcade);
        }

        public void Reset()
        {
            Arcade.Reset();
        }

        public void CloseScreen()
        {
            Show(false);
            Arcade.Reset();
            gameStateService.ChangeGameState(GameState.FreeRoam);
        }

        public void Input(Arcade.Input input)
        {
            Arcade.InputElement(input);
            UpdateInput(Arcade.UserInput.CurrentValue);
        }

        public void InputUp() => Input(Arcade.Input.Up);
        public void InputDown() => Input(Arcade.Input.Down);
        public void InputLeft() => Input(Arcade.Input.Left);
        public void InputRight() => Input(Arcade.Input.Right);

        public void EraseLast()
        {
            Arcade.DeleteLastElement();
        }

        public void Check()
        {
            if (Arcade.Check()) CloseScreen();
            else Reset();
        }

        private void ConnectArcade(Arcade arcade)
        {
            inputElementsImage = new Image[arcade.CodeLength];
            inputElementsRect = new RectTransform[arcade.CodeLength];

            foreach (Transform element in inputPanel.transform)
            {
                Destroy(element.gameObject);
            }

            for (int i = 0; i < arcade.CodeLength; i++)
            {
                GameObject element = Instantiate(elementPrefab, inputPanel.transform);
                inputElementsImage[i] = element.GetComponent<Image>();
                inputElementsImage[i].sprite = null;
                inputElementsImage[i].color = new Color(1, 1, 1, 0);
                inputElementsRect[i] = element.GetComponent<RectTransform>();
            }

            if (arcade != null) Arcade.UserInput
                .Subscribe(userInput => UpdateInput(userInput))
                .AddTo(this);
        }

        private void UpdateInput(Arcade.Input[] input)
        {
            for (int i = 0; i < input.Length; i++)
            {
                // if (input[i] == Arcade.Input.None)
                // {
                //     _inputElementsImage[i].sprite = null;
                //     _inputElementsImage[i].color = new Color(1, 1, 1, 0);
                // }
                // else
                // {
                Vector2 savedSize = inputElementsRect[i].sizeDelta;
                inputElementsImage[i].sprite = inputImages[input[i]];
                inputElementsImage[i].color = new Color(1, 1, 1, 1);
                inputElementsRect[i].sizeDelta = savedSize;
                // }
            }
        }
    }
}
