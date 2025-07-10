using Infrastructure;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;
using R3;

namespace Gameplay
{
    public class Arcade : MonoBehaviour
    {
        [Header("Settings")]
        [FormerlySerializedAs("_code")]
        [SerializeField] private Input[] code;
        [FormerlySerializedAs("_codeLenght")]
        [SerializeField] private int codeLength;
        [SerializeField] private FenceDoor fenceDoor;

        [Inject] private GameStateService gameStateService;
        [Inject] ArcadeManager arcadeManager;

        private int currentIndex;

        private ReactiveProperty<Input[]> userInput = new ReactiveProperty<Input[]>();

        public int CodeLength => codeLength;
        private ReadOnlyReactiveProperty<Input[]> UserInput => userInput.ToReadOnlyReactiveProperty();


        public void Start()
        {
            GameServicesInstaller.DiContainer.Inject(this);
            Reset();
        }

        public void Reset()
        {
            userInput.Value = new Input[codeLength];
            currentIndex = 0;
        }

        public void InputElement(Input input)
        {
            if (currentIndex < codeLength)
            {
                userInput.Value[currentIndex] = input;
                currentIndex++;
            }
        }

        public void DeleteLastElement()
        {
            if (currentIndex >= 0)
            {
                userInput.Value[currentIndex] = Input.None;
                currentIndex--;
            }
        }
        public bool Check()
        {
            if (userInput.Value.Contains(Input.None)) return false;
            for (int i = 0; i < codeLength; i++)
            {
                if (userInput.Value[i] != code[i]) return false;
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
}
