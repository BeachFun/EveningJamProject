using Infrastructure.Abstactions;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

/// <summary>
/// Предназначен для настройки запускаемых сцен в инспекторе Unity при инициализации главной сцены
/// </summary>
public class MonoSceneLoader : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Загрузка сцен при инициализации")]
    [SerializeField] private string[] sceneNames;

    [Inject] private ISceneLoader sceneLoader;

    private void Awake()
    {
        foreach (var sceneName in sceneNames)
        {
            sceneLoader.LoadSceneAsync(new()
            {
                SceneName = sceneName,
                Mode = LoadSceneMode.Additive
            });
        }
    }

    private void OnDestroy()
    {
        foreach (var sceneName in sceneNames)
        {
            sceneLoader.UnloadSceneAsync(sceneName);
        }
    }
}
