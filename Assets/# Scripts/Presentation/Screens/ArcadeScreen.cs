using Game;
using Infrastructure;
using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using Core;

public class ArcadeScreen : ScreenBase
{
    [Inject] private ArcadeManager arcadeManager;
    private Arcade Arcade => arcadeManager.ActiveArcade.Value;
    [SerializeField] private GameObject _inputPanel;
    [SerializeField] private GameObject _elementPrefab;
    [SerializeField] private SerializedDictionary<Arcade.Input, Sprite> _inputImages;
    private Image[] _inputElementsImage;
    private RectTransform[] _inputElementsRect;

    [Inject] private GameStateService gameStateService;
    protected override void Awake()
    {
        GameManagersInstaller.DiContainer.Inject(this);
        base.Awake();
        arcadeManager.ActiveArcade.Subscribe(
            arcade => ConnectArcade(arcade)
        ).AddTo(this);
        

        gameStateService.CurrentGameState.Subscribe(
            state => Show(state == GameState.Arcade)
        ).AddTo(this);
    }

    void Start()
    {
        if (Arcade != null) ConnectArcade(Arcade);
    }

    void ConnectArcade(Arcade arcade)
    {
        _inputElementsImage = new Image[arcade.CodeLenght];
        _inputElementsRect = new RectTransform[arcade.CodeLenght];
        foreach (Transform element in _inputPanel.transform)
        {
            Destroy(element.gameObject);
        }
        for (int i = 0; i < arcade.CodeLenght; i++)
        {
            GameObject element = Instantiate(_elementPrefab, _inputPanel.transform);
            _inputElementsImage[i] = element.GetComponent<Image>();
            _inputElementsImage[i].sprite = null;
            _inputElementsImage[i].color = new Color(1, 1, 1, 0);
            _inputElementsRect[i] = element.GetComponent<RectTransform>();
        }

        if (arcade != null) Arcade.UserInput.Subscribe(
                userInput => UpdateInput(userInput)
            ).AddTo(this);
    }

    public void CloseScreen()
    {
        Show(false);
        Arcade.Reset();
        gameStateService.ChangeGameState(GameState.FreeRoam);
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
                Vector2 savedSize = _inputElementsRect[i].sizeDelta;
                _inputElementsImage[i].sprite = _inputImages[input[i]];
                _inputElementsImage[i].color = new Color(1, 1, 1, 1);
                _inputElementsRect[i].sizeDelta = savedSize;
            // }
        }
    }

    public void Input(Arcade.Input input)
    {
        Arcade.InputElement(input);
        UpdateInput(Arcade.UserInput.Value);
    }
    
    public void InputUp()
    {
        Input(Arcade.Input.Up);
    }
    public void InputDown()
    {
        Input(Arcade.Input.Down);
    }
    public void InputLeft()
    {
        Input(Arcade.Input.Left);
    }
    public void InputRight()
    {
        Input(Arcade.Input.Right);
    }

    public void Reset()
    {
        Arcade.Reset();
    }
    public void EraseLast()
    {
        Arcade.DeleteLastElement();
    }

    public void Check()
    {
        if (Arcade.Check()) CloseScreen();
        else Reset();
    }
}