using Core.Gameplay;
using UnityEngine;
using System.Collections.Generic;

public class CameraDetector : MonoBehaviour, IActivatable, IDeactivable
{
    [Tooltip("Укажите маску слоёв, на которых нужно искать объекты")]
    public LayerMask targetLayerMask;

    [Tooltip("Если включено, будет показывать debug-сообщения")]
    public bool debugMode = true;

    private Camera mainCamera;
    private bool m_isActivated = true;

    private void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("MainCamera не найдена!");
        }
    }

    // Метод для поиска видимых объектов на целевом слое
    public List<GameObject> FindVisibleObjectsOnLayer()
    {
        List<GameObject> visibleObjects = new List<GameObject>();

        if (!m_isActivated) return visibleObjects;

        if (mainCamera == null)
        {
            Debug.LogError("MainCamera не назначена!");
            return visibleObjects;
        }

        // Получаем все объекты на целевом слое
        GameObject[] allObjects = FindObjectsOfType<GameObject>();

        foreach (GameObject obj in allObjects)
        {
            // Проверяем, находится ли объект на целевом слое
            if (((1 << obj.layer) & targetLayerMask) != 0)
            {
                // Проверяем, виден ли объект камере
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

    // Проверяет, виден ли объект камере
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

    // Пример использования: вызываем этот метод, когда нужно найти объекты
    [ContextMenu("Найти видимые объекты")]
    public void FindAndLogVisibleObjects()
    {
        FindVisibleObjectsOnLayer();
    }

    public void Activate()
    {
        m_isActivated = true;
    }

    public void Deactivate()
    {
        m_isActivated = false;
    }
}