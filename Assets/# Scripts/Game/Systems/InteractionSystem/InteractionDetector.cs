using Gameplay.Abstaction;
using UnityEngine;
using Zenject;

namespace Gameplay
{
    public class InteractionDetector : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float detectionRange = 3f;
        [SerializeField] private LayerMask interactableLayer;

        [Inject] private Interactor interactor;

        private Camera mainCamera;

        private void Start()
        {
            mainCamera = Camera.main;
            if (interactor == null)
            {
                Debug.LogError("Interactor reference is not set in InteractionDetector!");
            }
        }

        private void FixedUpdate()
        {
            IInteraction currentInteraction = DetectInteraction();

            if (currentInteraction == null || !currentInteraction.IsDeactivated)
            {
                interactor.ChangeInteraction(currentInteraction);
            }
        }

        /// <summary>
        /// Визуализация в редакторе
        /// </summary>
        private void OnDrawGizmosSelected()
        {
            if (mainCamera == null) return;

            Gizmos.color = Color.cyan;
            Vector3 rayOrigin = mainCamera.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0));
            Gizmos.DrawLine(rayOrigin, rayOrigin + mainCamera.transform.forward * detectionRange);
        }

        private IInteraction DetectInteraction()
        {
            if (Camera.main == null) return null;

            Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, detectionRange, interactableLayer))
            {
                return hit.collider.GetComponent<IInteraction>();
            }

            return null;
        }
    }
}
