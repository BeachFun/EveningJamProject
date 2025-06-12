using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Скрипт для создания структуры папок в проекте при его инициализации
/// </summary>
public static class ProjectStructureGenerator
{
    public static string[] dirs2D = {
        "# Art",
        "# Art/Sprites",
        "# Art/Animations",
        "# Art/Tilesets",

        "# Audio",
        "# Audio/Music",
        "# Audio/SFX",

        "# Prefabs",
        "# Prefabs/Characters",
        "# Prefabs/Enemies",
        "# Prefabs/Environment",

        "# Scripts",
        "# Scripts/Core",                               // Базовые интерфейсы, абстракции, архитектурные паттерны (BaseController, DI, etc)
        "# Scripts/Core/Interfaces",                    // Интерфейсы и абстракции
        "# Scripts/Core/Architecture",                  // Основа архитектуры проекта: base классы, DI и пр.
        "# Scripts/Core/Architecture/Presentation",     // Базовые типы для построения UI
        "# Scripts/Core/Extensions",                    // Расширения (extension methods)
                                                        
        "# Scripts/Data",                               // ScriptableObject'ы, сериализуемые модели, конфиги
        "# Scripts/Data/Configs",                       // ScriptableObject или JSON/XML конфигурации
        "# Scripts/Data/Configs/Global Services",
        "# Scripts/Data/Configs/Local Services",
        "# Scripts/Data/Models",                        // Plain C# объекты, сериализуемые данные
        "# Scripts/Data/StaticData",                    // Статичные данные (например, список уровней)
        "# Scripts/Data/ScriptableObjects",             // Раздел для SO-объектов
                                                        
        "# Scripts/Domain",                             // Игровая логика и бизнес-правила (независимы от Unity)
        "# Scripts/Domain/Entities",                    // Игровые сущности: Player, Enemy и пр.
        "# Scripts/Domain/UseCases",                    // Игровые действия и команды
        "# Scripts/Domain/Services",                    // Интерфейсы для сервисов (Input, Save и т.п.)
                                                        
        "# Scripts/Infrastructure",                     // Реализация систем и сервисов с Unity-зависимостями
        "# Scripts/Infrastructure/Services",            // Реализация сервисов: InputService, AudioService и т.п.
        "# Scripts/Infrastructure/Persistence",         // Сохранение/загрузка данных
        "# Scripts/Infrastructure/Networking",          // Работа с сетью, API и т.п.
                                                        
        "# Scripts/Presentation",                       // UI, визуальные компоненты, ViewModels
        "# Scripts/Presentation/Canvases",
        "# Scripts/Presentation/Screens",
        "# Scripts/Presentation/Elements",              // Простые панели, контроллеры UI
        "# Scripts/Presentation/Animations",            // Визуальные контроллеры, анимации
                                                        
        "# Scripts/Game",                               // Конкретная геймплейная реализация (сценарии, уровни)
        "# Scripts/Game/Managers",                      // GameManager, SceneManager и т.п.
        "# Scripts/Game/Systems",                       // MovementSystem, CombatSystem и прочее
        "# Scripts/Game/Characters",                    // Игрок, NPC, AI
        "# Scripts/Game/Environment",                   // Интерактивные объекты мира

        "# Scripts/Utilities",                          // Вспомогательные классы, дебаг тулзы, хелперы

        "# Scenes",

        "Settings",

        "Configs",                                    // Сериализованные конфигурации игры
        "Configs/Global Services",                    // Данные глабольных сервисов
        "Configs/Local Services",                     // Данные локальных сервисов

        "Tilemaps",

        "Shaders",

        "# UI",
        "# UI/Fonts",
        "# UI/Canvases",
        "# UI/Screens",
        "# UI/Sprites",
        "# UI/Elements",

        "Plugins",

        "ThirdParty",

        "Tests",
        "Tests/UnitTests",
        "Tests/IntegrationTests",
        "Tests/UITests",
    };

    public static string[] dirs3D = {
        "# Art",
        "# Art/Textures",
        "# Art/Materials",
        "# Art/Models",
        "# Art/Animations",

        "# Audio",
        "# Audio/Music",
        "# Audio/SFX",

        "# Prefabs",
        "# Prefabs/Characters",
        "# Prefabs/Environment",
        "# Prefabs/Props",

        "# Scripts",
        "# Scripts/Core",                               // Базовые интерфейсы, абстракции, архитектурные паттерны (BaseController, DI, etc)
        "# Scripts/Core/Interfaces",                    // Интерфейсы и абстракции
        "# Scripts/Core/Architecture",                  // Основа архитектуры проекта: base классы, DI и пр.
        "# Scripts/Core/Architecture/Presentation",     // Базовые типы для построения UI
        "# Scripts/Core/Extensions",                    // Расширения (extension methods)
        
        "# Scripts/Data",                               // ScriptableObject'ы, сериализуемые модели, конфиги
        "# Scripts/Data/Configs",                       // ScriptableObject или JSON/XML конфигурации
        "# Scripts/Data/Configs/Global Services",
        "# Scripts/Data/Configs/Local Services",
        "# Scripts/Data/Models",                        // Plain C# объекты, сериализуемые данные
        "# Scripts/Data/StaticData",                    // Статичные данные (например, список уровней)
        "# Scripts/Data/ScriptableObjects",             // Раздел для SO-объектов
        
        "# Scripts/Domain",                             // Игровая логика и бизнес-правила (независимы от Unity)
        "# Scripts/Domain/Entities",                    // Игровые сущности: Player, Enemy и пр.
        "# Scripts/Domain/UseCases",                    // Игровые действия и команды
        "# Scripts/Domain/Services",                    // Интерфейсы для сервисов (Input, Save и т.п.)
        
        "# Scripts/Infrastructure",                     // Реализация систем и сервисов с Unity-зависимостями
        "# Scripts/Infrastructure/Services",            // Реализация сервисов: InputService, AudioService и т.п.
        "# Scripts/Infrastructure/Persistence",         // Сохранение/загрузка данных
        "# Scripts/Infrastructure/Networking",          // Работа с сетью, API и т.п.
        
        "# Scripts/Presentation",                       // UI, визуальные компоненты, ViewModels
        "# Scripts/Presentation/Canvases",
        "# Scripts/Presentation/Screens",
        "# Scripts/Presentation/Elements",              // Простые панели, контроллеры UI
        "# Scripts/Presentation/Animations",            // Визуальные контроллеры, анимации
        
        "# Scripts/Game",                               // Конкретная геймплейная реализация (сценарии, уровни)
        "# Scripts/Game/Managers",                      // GameManager, SceneManager и т.п.
        "# Scripts/Game/Systems",                       // MovementSystem, CombatSystem и прочее
        "# Scripts/Game/Characters",                    // Игрок, NPC, AI
        "# Scripts/Game/Environment",                   // Интерактивные объекты мира
        
        "# Scripts/Utilities",                          // Вспомогательные классы, дебаг тулзы, хелперы

        "# Scenes",

        "Settings",

        "Configs",                                    // Сериализованные конфигурации игры
        "Configs/Global Services",                    // Данные глабольных сервисов
        "Configs/Local Services",                     // Данные локальных сервисов

        "Shaders",

        "# UI",
        "# UI/Fonts",
        "# UI/Canvases",
        "# UI/Screens",
        "# UI/Sprites",
        "# UI/Elements",

        "Plugins",

        "ThirdParty",

        "Tests",
        "Tests/UnitTests",
        "Tests/IntegrationTests",
        "Tests/UITests",
    };

    public static string[] basicScenePathes =
    {
        "Assets/# Scenes/Bootstrap.unity",
        "Assets/# Scenes/Loading.unity",    // Окружение на экране загрузки игры
        "Assets/# Scenes/PreGame.unity",   // Окружение в главном меню
        "Assets/# Scenes/Game.unity",        // Главная сцена игры, где игрок играет
        "Assets/# Scenes/GUI.unity"
    };

    public static string[] extendedScenePathes =
    {
        "Assets/# Scenes/Bootstrap.unity",
        "Assets/# Scenes/Loading.unity",            // Окружение на экране загрузки игры
        "Assets/# Scenes/PreGame.unity",           // Окружение в главном меню
        "Assets/# Scenes/Game.unity",               // Главная сцена игры, где игрок играет
        "Assets/# Scenes/GameEnvironment.unity",    // Ядро (менеджеры, сервисы)
        "Assets/# Scenes/GameGameplay.unity",       // Статичное окружение
        "Assets/# Scenes/GUI.unity"                 // Динамические игровые объекты
    };


    /// <summary>
    /// Создает папки специфичные для 2D проектов
    /// </summary>
    [MenuItem("Tools/Generate 2D Project Structure")]
    public static void Generate2D() => GenerateFolders(dirs2D);

    /// <summary>
    /// Создает папки специфичные для 3D проектов
    /// </summary>
    [MenuItem("Tools/Generate 3D Project Structure")]
    public static void Generate3D() => GenerateFolders(dirs3D);


    private static void GenerateFolders(string[] dirs)
    {
        foreach (string dir in dirs)
        {
            string path = Path.Combine("Assets", dir);

            if (!AssetDatabase.IsValidFolder(path))
            {
                Directory.CreateDirectory(path);
                // File.Create(Path.Combine(path, ".gitkeep")).Dispose();
                Debug.Log($"🆕 Create directory: {path}");
            }
        }

        AssetDatabase.Refresh();
        Debug.Log("📁 Folder structure generation complete!");
    }

    /// <summary>
    /// Создает базовые пустые сцены и добавляет их в BuildSettings
    /// </summary>
    [MenuItem("Tools/Generate Scenes - basic")]
    public static void GenerateScenesSimple()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);

        foreach (string path in basicScenePathes)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) is null)
            {
                EditorSceneManager.SaveScene(scene, path);
                Debug.Log($"🆕 Create scene: {path}");
            }
            if (!EditorBuildSettings.scenes.Any(x => x.path == path))
            {
                EditorBuildSettings.scenes = EditorBuildSettings.scenes
                    .Append(new EditorBuildSettingsScene(path, true))
                    .ToArray();
                Debug.Log($"➕ Add scene to BuildSettings: {path}");
            }
        }

        Debug.Log("Scenes generation complete!");
    }
}
