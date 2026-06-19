using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public static class GameMenuSetup
{
    private const string MainMenuPath = "Assets/Scenes/MainMenu.unity";
    private const string MainScenePath = "Assets/Scenes/MainScene.unity";
    private const string WinScreenPath = "Assets/Scenes/WinScreen.unity";

    [MenuItem("GADS7331/Setup Menu System")]
    public static void Setup()
    {
        CreateMainMenuScene();
        CreateWinScreenScene();
        AddToMainScene();
        UpdateBuildSettings();
        AssetDatabase.SaveAssets();
        Debug.Log("GADS7331 menu system setup complete.");
    }

    public static void SetupFromBatch()
    {
        Setup();
        EditorApplication.Exit(0);
    }

    private static void CreateMainMenuScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        EnsureEventSystem();

        var canvas = CreateCanvas("Canvas");
        var sceneLoader = new GameObject("SceneLoader").AddComponent<SceneLoader>();

        CreateTitleText(canvas.transform, "Puzzle Cave", 72, new Vector2(0f, 120f));
        CreateMenuButton(canvas.transform, "Start Game", new Vector2(0f, -20f), sceneLoader.LoadMainScene);
        CreateMenuButton(canvas.transform, "Quit", new Vector2(0f, -90f), sceneLoader.QuitGame);

        EditorSceneManager.SaveScene(scene, MainMenuPath);
    }

    private static void CreateWinScreenScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        EnsureEventSystem();

        var canvas = CreateCanvas("Canvas");
        var sceneLoader = new GameObject("SceneLoader").AddComponent<SceneLoader>();

        CreateTitleText(canvas.transform, "You Escaped!", 64, new Vector2(0f, 120f));
        CreateMenuButton(canvas.transform, "Play Again", new Vector2(0f, -20f), sceneLoader.LoadMainScene);
        CreateMenuButton(canvas.transform, "Quit", new Vector2(0f, -90f), sceneLoader.QuitGame);

        EditorSceneManager.SaveScene(scene, WinScreenPath);
    }

    private static void AddToMainScene()
    {
        var scene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
        EnsureEventSystem();

        if (GameObject.Find("PauseMenuCanvas") == null)
        {
            var pauseCanvas = CreateCanvas("PauseMenuCanvas");
            pauseCanvas.SetActive(false);

            CreateFullScreenPanel(pauseCanvas.transform, new Color(0f, 0f, 0f, 0.65f));

            var pauseMenu = new GameObject("PauseMenuManager").AddComponent<PauseMenu>();
            var pauseMenuSo = new SerializedObject(pauseMenu);
            pauseMenuSo.FindProperty("pauseMenuCanvas").objectReferenceValue = pauseCanvas;
            pauseMenuSo.ApplyModifiedPropertiesWithoutUndo();

            var pauseMenuComponent = pauseMenu.GetComponent<PauseMenu>();
            CreateMenuButton(pauseCanvas.transform, "Resume", new Vector2(0f, 40f), pauseMenuComponent.Resume);
            CreateMenuButton(pauseCanvas.transform, "Restart", new Vector2(0f, -30f), pauseMenuComponent.Restart);
            CreateMenuButton(pauseCanvas.transform, "Quit to Menu", new Vector2(0f, -100f), pauseMenuComponent.QuitToMenu);
        }

        if (GameObject.Find("WinTrigger") == null)
        {
            var winTriggerGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            winTriggerGo.name = "WinTrigger";
            winTriggerGo.transform.position = new Vector3(0f, 1f, 20f);
            winTriggerGo.transform.localScale = new Vector3(8f, 3f, 4f);

            var renderer = winTriggerGo.GetComponent<MeshRenderer>();
            if (renderer != null)
                renderer.enabled = false;

            var collider = winTriggerGo.GetComponent<BoxCollider>();
            collider.isTrigger = true;

            winTriggerGo.AddComponent<WinTrigger>();
        }

        EditorSceneManager.SaveScene(scene);
    }

    private static void UpdateBuildSettings()
    {
        var scenes = new List<EditorBuildSettingsScene>
        {
            new EditorBuildSettingsScene(MainMenuPath, true),
            new EditorBuildSettingsScene(MainScenePath, true),
            new EditorBuildSettingsScene(WinScreenPath, true)
        };

        EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static void EnsureEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() != null)
            return;

        var eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<StandaloneInputModule>();
    }

    private static GameObject CreateCanvas(string canvasName)
    {
        var canvasGo = new GameObject(canvasName, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.layer = LayerMask.NameToLayer("UI");

        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(800f, 600f);

        var rectTransform = canvasGo.GetComponent<RectTransform>();
        rectTransform.localScale = Vector3.one;
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

        return canvasGo;
    }

    private static void CreateFullScreenPanel(Transform parent, Color color)
    {
        var panelGo = new GameObject("BackgroundPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panelGo.layer = LayerMask.NameToLayer("UI");
        panelGo.transform.SetParent(parent, false);

        var rectTransform = panelGo.GetComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

        var image = panelGo.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = true;
    }

    private static void CreateTitleText(Transform parent, string text, float fontSize, Vector2 anchoredPosition)
    {
        var textGo = new GameObject("TitleText", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textGo.layer = LayerMask.NameToLayer("UI");
        textGo.transform.SetParent(parent, false);

        var rectTransform = textGo.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = anchoredPosition;
        rectTransform.sizeDelta = new Vector2(700f, 120f);

        var tmp = textGo.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
    }

    private static void CreateMenuButton(Transform parent, string label, Vector2 anchoredPosition, UnityEngine.Events.UnityAction onClick)
    {
        var buttonGo = new GameObject(label + "Button", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonGo.layer = LayerMask.NameToLayer("UI");
        buttonGo.transform.SetParent(parent, false);

        var rectTransform = buttonGo.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = anchoredPosition;
        rectTransform.sizeDelta = new Vector2(260f, 55f);

        var image = buttonGo.GetComponent<Image>();
        image.color = new Color(0.2f, 0.2f, 0.2f, 0.95f);

        var button = buttonGo.GetComponent<Button>();
        UnityEventTools.AddPersistentListener(button.onClick, onClick);

        var textGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textGo.layer = LayerMask.NameToLayer("UI");
        textGo.transform.SetParent(buttonGo.transform, false);

        var textRect = textGo.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        var tmp = textGo.GetComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 24;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
    }
}
