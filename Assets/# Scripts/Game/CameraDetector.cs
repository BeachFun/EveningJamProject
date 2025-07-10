using Core.Gameplay;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay
{
    public class CameraDetector : MonoBehaviour, IActivatable, IDeactivable
    {
        [Tooltip("Укажите маску слоёв, на которых нужно искать объекты")]
        [SerializeField] private LayerMask targetLayerMask;
        [Tooltip("Если включено, будет показывать debug-сообщения")]
        [SerializeField] private bool debugMode = true;

        private Camera mainCamera;
        private bool isActivated = true;


        private void Start()
        {
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                Debug.LogError("MainCamera не найдена!");
            }
        }

        /// <summary>
        /// Метод для поиска видимых объектов на целевом слое
        /// </summary>
        public List<GameObject> FindVisibleObjectsOnLayer()
        {
            List<GameObject> visibleObjects = new List<GameObject>();

            if (!isActivated) return visibleObjects;

            if (mainCamera == null)
            {
                Debug.LogError("MainCamera не назначена!");
                return visibleObjects;
            }

            GameObject[] allObjects = FindObjectsOfType<GameObject>();

            foreach (GameObject obj in allObjects)
            {
                if (((1 << obj.layer) & targetLayerMask) != 0)
                {
                    if (IsVisibleByCamera(obj))
                    {
                        visibleObjects.Add(obj);

                        if (debugMode)
                        {
                            Debug.Log($"Объект {obj.name} виден камере", obj);
                        }
                    }
                }
            }

            if (debugMode)
            {
                Debug.Log($"Найдено видимых объектов: {visibleObjects.Count}");
            }

            return visibleObjects;
        }

        [ContextMenu("Найти видимые объекты")]
        public void FindAndLogVisibleObjects()
        {
            FindVisibleObjectsOnLayer();
        }

        public void Activate()
        {
            isActivated = true;
        }

        public void Deactivate()
        {
            isActivated = false;
        }

        private bool IsVisibleByCamera(GameObject obj)
        {
            Renderer renderer = obj.GetComponent<Renderer>();
            if (renderer == null || !renderer.isVisible)
            {
                return false;
            }

            // Дополнительная проверка с помощью Raycast (опционально)
            Vector3 viewportPos = mainCamera.WorldToViewportPoint(obj.transform.position);
            if (viewportPos.x >= 0 && viewportPos.x <= 1 &&
                viewportPos.y >= 0 && viewportPos.y <= 1 &&
                viewportPos.z > 0)
            {
                return true;
            }

            return false;
        }
    }
}
