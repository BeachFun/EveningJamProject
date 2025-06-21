using System.Linq;
using UnityEngine;
using R3;
using Zenject;
using Infrastructure;

public class Arcade : MonoBehaviour
{
    [Inject] private GameStateService gameStateService;
    [Inject] ArcadeManager arcadeManager;
    [SerializeField] private Input[] _code;
    [SerializeField] private int _codeLenght;
    public int CodeLenght => _codeLenght;

    public ReactiveProperty<Input[]> UserInput = new ReactiveProperty<Input[]>();
    
    private int currentIndex;

    [SerializeField] private FenceDoor fenceDoor; 

    public void Start()
    {
        GameServicesInstaller.DiContainer.Inject(this);
        Reset();
    }

    public void Reset()
    {
        UserInput.Value = new Input[_codeLenght];
        currentIndex = 0;
    }

    public void InputElement(Input input)
    {
        if (currentIndex < _codeLenght)
        {
            UserInput.Value[currentIndex] = input;
            currentIndex++;
        }
    }

    public void DeleteLastElement()
    {
        if (currentIndex >= 0)
        {
            UserInput.Value[currentIndex] = Input.None;
            currentIndex--;
        }
    }
    public bool Check()
    {
        if (UserInput.Value.Contains(Input.None)) return false;
        for (int i = 0; i < _codeLenght; i++)
        {
            if (UserInput.Value[i] != _code[i]) return false;
        }
        fenceDoor.UnLock();
        return true;
    }

    public void Interact()
    {
        arcadeManager.SetActiveArcade(this);
        gameStateService.ChangeGameState(GameState.Arcade);
    }
    
    public enum Input
    {
        None,
        Up,
        Down,
        Right,
        Left
    }
}