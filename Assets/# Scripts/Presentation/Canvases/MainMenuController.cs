using Infrastructure;
using UnityEngine;
using Zenject;

public class MainMenuController : MonoBehaviour
{
    [Inject] private SceneService sceneLoadingService;

    public void LoadSceneAsync(string sceneName)
    {
        sceneLoadingService.GoToGameScene(sceneName);
    }

    public void OnExitButton()
    {
        Application.Quit();
    }
}
