using UnityEngine;
using Zenject;


public class PlayerManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private GameObject playerPrefab;

    [Inject] private DiContainer container;
    [Inject] private CheckpointManager checkpointManager;

    private PlayerController currentPlayer;

    public PlayerController Player => currentPlayer;


    private void Start()
    {
        SpawnPlayer();
    }

    /// <summary>
    /// Спавнит игрока в указанной точке спавна
    /// </summary>
    public void SpawnPlayer()
    {
        if (currentPlayer != null)
        {
            Destroy(currentPlayer);
        }

        if (playerPrefab != null && spawnPoint != null)
        {
            currentPlayer = Instantiate(playerPrefab, spawnPoint.position, spawnPoint.rotation)
                .GetComponent<PlayerController>();

            container.Inject(currentPlayer);

            currentPlayer.OnKilled.AddListener(OnKill);
        }
        else
        {
            Debug.LogError("PlayerPrefab or SpawnPoint not assigned in CursorManager!");
        }
    }

    public void KillPlayer() => currentPlayer?.Kill();
    public void OnKill()
    {
        Checkpoint point = checkpointManager.CurrentCheckpoint.CurrentValue;

        if (point is null) SpawnPlayer();
        else
        {
            currentPlayer.fpsController.enabled = false;
            Vector3 pos = point.transform.position;
            pos.y += 2f;
            currentPlayer.transform.position = pos;
            currentPlayer.transform.rotation = point.transform.rotation;
            currentPlayer.fpsController.enabled = true;
        }
    }
}
