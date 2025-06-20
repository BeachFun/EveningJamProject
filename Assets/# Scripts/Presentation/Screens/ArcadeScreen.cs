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
    [SerializeField] private Arcade _arcade;
    [SerializeField] private GameObject _inputPanel;
    [SerializeField] private GameObject _elementPrefab;
    [SerializeField] private SerializedDictionary<Arcade.Input, Sprite> _inputImages;
    private Image[] _inputElements;

    [Inject] private GameStateService gameStateService;
    protected override void Awake()
    {
        base.Awake();
        _arcade.UserInput.Subscribe(
            userInput => UpdateInput(userInput)
        ).AddTo(this);

        gameStateService.CurrentGameState.Subscribe(
            state => Show(state == GameState.Arcade)
        ).AddTo(this);
    }

    void Start()
    {
        _inputElements = new Image[_arcade.CodeLenght];
        foreach (Transform element in _inputPanel.transform)
        {
            Destroy(element.gameObject);
        }
        for (int i = 0; i < _arcade.CodeLenght; i++)
        {
            _inputElements[i] = Instantiate(_elementPrefab, _inputPanel.transform).GetComponent<Image>();
            _inputElements[i].sprite = null;
        }
    }

    public void CloseScreen()
    {
        Show(false);
        gameStateService.ChangeGameState(GameState.FreeRoam);
    }

    private void UpdateInput(Arcade.Input[] input)
    {
        for (int i = 0; i < input.Length; i++)
        {
            _inputElements[i].sprite = _inputImages[input[i]];
        }
    }

    public void Input(Arcade.Input input)
    {
        _arcade.InputElement(input);
    }

    public void EraseLast()
    {
        _arcade.DeleteLastElement();
    }

    public void Check()
    {
        if (_arcade.Check()) CloseScreen();
    }
}