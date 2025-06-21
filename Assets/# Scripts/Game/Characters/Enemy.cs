using Infrastructure;
using R3;
using UnityEngine;
using Zenject;

public class Enemy : MonoBehaviour
{
    [SerializeField] private ICharacterComponent[] enemyComponents;

    [Inject] private GameStateService gameStateService;

    private void Awake()
    {
        GameServicesInstaller.DiContainer.Inject(this);

        gameStateService.CurrentGameState
            .Subscribe(state => this.gameObject.SetActive(state == GameState.FreeRoam))
            .AddTo(this);
    }

    public void ShowOutline(bool isShow)
    {
        // Логика подсветки (например, через Shader или отдельный Mesh)
    }
}