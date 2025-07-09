using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

namespace Infrastructure
{
    /// <summary>
    /// Сервис реализующий динамичную загрузку/выгрузку <see cref="CanvasBase"/>
    /// </summary>
    public class UIService : MonoBehaviour
    {
        [FormerlySerializedAs("_canvasHashTable")]
        [SerializeField] private KeyCanvasPair[] canvasHashTable;

        [Inject] private DiContainer container; // TODO: Реализовать динамичное инжектирование зависимостей

        private Dictionary<string, CanvasBase> canvases = new();


        private void Awake()
        {
            print("UI Service is initialized");
        }

        private void Start()
        {
            print("UI Service is Started");
        }

        public void OpenCanvas(string canvasName)
        {
            var pair = canvasHashTable.FirstOrDefault(x => x.canvasName == canvasName);

            if (pair is null)
            {
                Debug.LogWarning("Не удалось создать Screen на сцене. Screen с таким именем в хэш-таблице не существует...");
                return;
            }

            CanvasBase canvasPrefab = pair.canvasPrefab;

            if (canvasPrefab is null)
            {
                Debug.LogError("Не удалось создать Screen на сцене. Нет ссылки на префаб canvas с UI!");
                return;
            }

            GameObject canvasGO = Instantiate(canvasPrefab.gameObject);

            CanvasBase canvas = canvasGO.GetComponent<CanvasBase>();
            if (canvas is null)
            {
                Debug.LogWarning("Не удалось создать Screen на сцене. К canvas не прикреплен скрипт для UI...");
                DestroyImmediate(canvasGO);
                return;
            }
            canvas.Show(true);
            canvas.VisibleUpdated += CanvasVisibleUpdatedHandler; // Смысла в отписке от события нет, ведь Сервис UI обязан быть всегда
            container.Inject(canvas);

            canvases.Add(canvasName, canvas);
            print($"Screen {canvasName} открыт");
        }

        public void CloseCanvas(string canvasName)
        {
            if (!canvases.ContainsKey(canvasName)) return;

            canvases[canvasName].Show(false);
        }

        private void CanvasVisibleUpdatedHandler(CanvasBase canvas, bool isShow)
        {
            if (isShow) return;

            string key = canvases.FirstOrDefault(kv => kv.Value == canvas).Key;
            if (key != null)
            {
                canvases.Remove(key);
                Destroy(canvas.gameObject);
            }
        }
    }

    [System.Serializable]
    public class KeyCanvasPair
    {
        public string canvasName;
        public CanvasBase canvasPrefab;
    }
}
