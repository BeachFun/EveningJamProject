using Infrastructure;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;
using R3;

namespace Gameplay
{
    [RequireComponent(typeof(EnemyVision), typeof(EnemyMovement), typeof(CharacterVoice))]
    public class Enemy : MonoBehaviour
    {
        [Inject] private GameoverManager gameoverManager;
        [Inject] private GameStateService gameStateService;

        private List<CharacterComponent> components;

        public EnemyVision Vision { get; private set; }
        public EnemyMovement Movement { get; private set; }
        public CharacterVoice Voice { get; private set; }


        private void Awake()
        {
            components = GetComponents<CharacterComponent>().ToList();

            Vision = GetComponent<EnemyVision>();
            Movement = GetComponent<EnemyMovement>();
            Voice = GetComponent<CharacterVoice>();

            Vision.VisibleTarget
                .Where(target => target is not null)
                .Subscribe(value => gameoverManager.Finish(GameoverState.LoseDetected))
                .AddTo(this);

            gameStateService.CurrentGameState
                .Where(state => state == GameState.Paused ||
                                state == GameState.GameOver ||
                                state == GameState.Arcade)
                .Subscribe(value =>
                {
                    components.ForEach(x => x.Deactivate());
                })
                .AddTo(this);

            gameStateService.CurrentGameState
                .Where(state => state == GameState.FreeRoam)
                .Subscribe(value =>
                {
                    components.ForEach(x => x.Activate());
                })
                .AddTo(this);
        }

        /// <summary>
        /// Преследование цели
        /// </summary>
        public void OnPlayerSpotted(Transform player)
        {
            Movement.Target = player;
        }

        /// <summary>
        /// Возвращение к обычному состоянию
        /// </summary>
        public void OnLoseSight()
        {
            Movement.ReturnToPatrol();
        }

        public void ShowOutline(bool isShow)
        {
            // Логика подсветки (например, через Shader или отдельный Mesh)
        }
    }
}
