using UnityEngine;
using Zenject;

namespace Gameplay
{
    public class PlayerManager : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private GameObject playerPrefab;

        [Inject] private CheckpointManager checkpointManager;

        private Player currentPlayer;

        public Player Player => currentPlayer;


        private void Start()
        {
            SpawnPlayer();
        }

        private void OnDestroy()
        {
            if (currentPlayer is not null)
            {
                Destroy(currentPlayer.gameObject);
            }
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
                    .GetComponent<Player>();

                GameManagersInstaller.DiContainer.Inject(currentPlayer);

                currentPlayer.OnKilled.AddListener(KillHandler);
            }
            else
            {
                Debug.LogError("PlayerPrefab or SpawnPoint not assigned in CursorManager!");
            }
        }

        public void KillPlayer() => currentPlayer?.Kill();

        private void KillHandler()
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
}
