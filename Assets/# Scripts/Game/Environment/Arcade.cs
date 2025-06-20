using System.Linq;
using UnityEngine;
using R3;

public class Arcade : MonoBehaviour
{

    [SerializeField] private Input[] _code;
    [SerializeField] private int _codeLenght;
    public int CodeLenght => _codeLenght;

    public ReactiveProperty<Input[]> UserInput = new ReactiveProperty<Input[]>();
    // private Input[] _userInput;
    
    private int currentIndex;

    public void Start()
    {
        Reset();
    }

    public void Reset()
    {
        UserInput.Value = new Input[_codeLenght];
        currentIndex = 0;
    }

    public void InputElement(Input input)
    {
        UserInput.Value[currentIndex] = input;
        currentIndex++;
    }

    public void DeleteLastElement()
    {
        UserInput.Value[currentIndex] = Input.None;
        currentIndex--;
    }
    public bool Check()
    {
        if (UserInput.Value.Contains(Input.None)) return false;
        for (int i = 0; i < _codeLenght; i++)
        {
            if (UserInput.Value[i] != _code[i]) return false;
        }
        return true;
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