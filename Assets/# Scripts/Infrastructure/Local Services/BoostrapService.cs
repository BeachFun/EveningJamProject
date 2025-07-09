using Core;
using Infrastructure.Abstactions;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace Infrastructure
{
    /// <summary>
    /// Локальный сервис для запуска игры после загрузки ресурсов
    /// </summary>
    public class BoostrapService : ServiceBase
    {
        [SerializeField] private float delayBeforeLoad;

        [Inject] private ISceneLoader sceneLoader;

        public override void Startup()
        {
            StartCoroutine(ToPreGame());
        }

        private IEnumerator ToPreGame()
        {
            yield return new WaitForSeconds(delayBeforeLoad);

            sceneLoader.LoadSceneAsync(new()
            {
                SceneName = "PreGame",
                Mode = LoadSceneMode.Additive
            });
            sceneLoader.UnloadSceneAsync("Bootstrap");
        }
    }
}
