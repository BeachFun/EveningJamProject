using Infrastructure;
using UnityEngine;
using Zenject;
using R3;

namespace Presentation.Canvases
{
    /// <summary>
    /// Отвечает за отображение пользовательского интерфейса до игры
    /// </summary>
    /// <remarks>
    /// Canvas активируется только при переходе в состояние <see cref="GlobalGameState.PreGame"/>.
    /// Подписывается на изменения глобального состояния.
    /// </remarks>
    public class MMCanvas : CanvasBase
    {
        [Inject] private SceneService sceneLoadingService;
        [Inject] private GlobalStateService gameStateService;

        private void Awake()
        {
            gameStateService.CurrentGameState
                .Subscribe(state => Show(state == GlobalGameState.PreGame))
                .AddTo(this);
        }

        public void LoadSceneAsync(string sceneName)
        {
            sceneLoadingService.GoToGameScene(sceneName);
        }

        public void OnExitButton()
        {
            Application.Quit();
        }
    }
}
