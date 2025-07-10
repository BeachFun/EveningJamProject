using Core.Gameplay;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

namespace Gameplay
{
    public class Checkpoint : MonoBehaviour, IActivatable
    {
        [Header("Settings")]
        [FormerlySerializedAs("_isUseItOnes")]
        [SerializeField] private bool isUseItOnes = true;

        [Inject] private CheckpointManager manager;

        private bool isActivated;

        public void Activate()
        {
            if (isActivated) return;

            if (isUseItOnes) isActivated = true;
            manager.SwapCheckpoint(this);
        }
    }
}
