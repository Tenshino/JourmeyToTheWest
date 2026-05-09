using JourneyToTheWest.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace JourneyToTheWest.Editor
{
    public static class SceneSetupGenerator
    {
        [MenuItem("JourneyToTheWest/Setup Prototype Scene Skeleton")]
        public static void GenerateSceneSkeleton()
        {
            GameObject gameRoot = GetOrCreateRoot("GameRoot");
            EnsureComponent<DayLoopManager>(gameRoot);

            GameObject canvasRoot = GetOrCreateRoot("UICanvas");
            EnsureCanvas(canvasRoot);
            EnsureEventSystem();

            GameObject mainMenuRoot = EnsurePanel(canvasRoot.transform, "MainMenuRoot", Vector2.zero, Vector2.one, new Color(0.03f, 0.025f, 0.02f, 0.96f));
            GameObject backdropRoot = EnsurePanel(mainMenuRoot.transform, "BackdropRoot", Vector2.zero, Vector2.one, new Color(0.07f, 0.05f, 0.04f, 0.28f));
            EnsurePanel(backdropRoot.transform, "TopGlow", new Vector2(0.18f, 0.72f), new Vector2(0.82f, 0.96f), new Color(0.32f, 0.22f, 0.14f, 0.14f));
            EnsurePanel(backdropRoot.transform, "HorizonBand", new Vector2(0f, 0.18f), new Vector2(1f, 0.34f), new Color(0.17f, 0.11f, 0.07f, 0.22f));
            EnsurePanel(backdropRoot.transform, "FloorShade", new Vector2(0f, 0f), new Vector2(1f, 0.12f), new Color(0f, 0f, 0f, 0.18f));

            GameObject mainPanel = EnsurePanel(mainMenuRoot.transform, "MainPanel", new Vector2(0.34f, 0.16f), new Vector2(0.66f, 0.84f), new Color(0.14f, 0.1f, 0.08f, 0.95f));
            EnsureText(mainPanel.transform, "TitleText", 34, TextAnchor.UpperCenter, new Vector2(0.08f, 0.78f), new Vector2(0.92f, 0.96f));
            EnsureText(mainPanel.transform, "SubtitleText", 17, TextAnchor.UpperCenter, new Vector2(0.12f, 0.69f), new Vector2(0.88f, 0.78f));
            EnsureButton(mainPanel.transform, "StartGameButton", "开始游戏", new Vector2(0.16f, 0.5f), new Vector2(0.84f, 0.6f));
            EnsureButton(mainPanel.transform, "ContinueGameButton", "继续游戏", new Vector2(0.16f, 0.37f), new Vector2(0.84f, 0.47f));
            EnsureButton(mainPanel.transform, "SettingsButton", "设置", new Vector2(0.16f, 0.24f), new Vector2(0.84f, 0.34f));
            EnsureButton(mainPanel.transform, "ExitButton", "退出", new Vector2(0.16f, 0.11f), new Vector2(0.84f, 0.21f));

            GameObject infoPanel = EnsurePanel(mainMenuRoot.transform, "InfoPanel", new Vector2(0.03f, 0.03f), new Vector2(0.33f, 0.17f), new Color(0.09f, 0.07f, 0.06f, 0.85f));
            EnsureText(infoPanel.transform, "InfoText", 16, TextAnchor.LowerLeft, new Vector2(0.04f, 0.12f), new Vector2(0.96f, 0.88f));

            GameObject difficultyPanel = EnsurePanel(mainMenuRoot.transform, "DifficultyPanel", new Vector2(0.3f, 0.16f), new Vector2(0.7f, 0.84f), new Color(0.14f, 0.1f, 0.08f, 0.97f));
            EnsureText(difficultyPanel.transform, "DifficultyTitle", 30, TextAnchor.UpperCenter, new Vector2(0.08f, 0.8f), new Vector2(0.92f, 0.94f));
            EnsureText(difficultyPanel.transform, "DifficultyInfo", 18, TextAnchor.UpperLeft, new Vector2(0.12f, 0.46f), new Vector2(0.88f, 0.76f));
            EnsureButton(difficultyPanel.transform, "EasyButton", "简单", new Vector2(0.18f, 0.31f), new Vector2(0.82f, 0.4f));
            EnsureButton(difficultyPanel.transform, "NormalButton", "普通", new Vector2(0.18f, 0.2f), new Vector2(0.82f, 0.29f));
            EnsureButton(difficultyPanel.transform, "HardButton", "困难", new Vector2(0.18f, 0.09f), new Vector2(0.82f, 0.18f));
            EnsureButton(difficultyPanel.transform, "BackButton", "返回", new Vector2(0.18f, 0.01f), new Vector2(0.82f, 0.08f));

            GameObject settingsPanel = EnsurePanel(mainMenuRoot.transform, "SettingsPanel", new Vector2(0.3f, 0.2f), new Vector2(0.7f, 0.8f), new Color(0.14f, 0.1f, 0.08f, 0.97f));
            EnsureText(settingsPanel.transform, "SettingsTitle", 30, TextAnchor.UpperCenter, new Vector2(0.08f, 0.78f), new Vector2(0.92f, 0.94f));
            EnsureText(settingsPanel.transform, "SettingsText", 18, TextAnchor.UpperLeft, new Vector2(0.1f, 0.28f), new Vector2(0.9f, 0.7f));
            EnsureButton(settingsPanel.transform, "CloseSettingsButton", "返回", new Vector2(0.18f, 0.06f), new Vector2(0.82f, 0.16f));

            GameObject hudRoot = EnsurePanel(canvasRoot.transform, "HUDRoot", new Vector2(0f, 0.78f), new Vector2(1f, 1f), new Color(0.1f, 0.08f, 0.07f, 0.78f));
            EnsureText(hudRoot.transform, "HeaderText", 22, TextAnchor.UpperLeft, Vector2.zero, Vector2.one);
            EnsureText(hudRoot.transform, "LogText", 16, TextAnchor.MiddleLeft, Vector2.zero, Vector2.one);
            EnsureText(hudRoot.transform, "AlertText", 16, TextAnchor.LowerLeft, Vector2.zero, Vector2.one);

            GameObject navRoot = EnsurePanel(canvasRoot.transform, "NavRoot", new Vector2(0f, 0f), new Vector2(1f, 0.14f), new Color(0.08f, 0.08f, 0.1f, 0.88f));
            EnsureButton(navRoot.transform, "InteriorButton", "车内", new Vector2(0.02f, 0.15f), new Vector2(0.16f, 0.85f));
            EnsureButton(navRoot.transform, "ExteriorButton", "车外", new Vector2(0.18f, 0.15f), new Vector2(0.32f, 0.85f));
            EnsureButton(navRoot.transform, "MapButton", "地图", new Vector2(0.34f, 0.15f), new Vector2(0.48f, 0.85f));
            EnsureButton(navRoot.transform, "TravelButton", "继续赶路到黄昏", new Vector2(0.62f, 0.12f), new Vector2(0.98f, 0.88f));

            GameObject interiorRoot = EnsurePanel(canvasRoot.transform, "InteriorRoot", new Vector2(0.02f, 0.18f), new Vector2(0.48f, 0.76f), new Color(0.36f, 0.24f, 0.16f, 0.9f));
            EnsureText(interiorRoot.transform, "InteriorText", 18, TextAnchor.UpperLeft, Vector2.zero, Vector2.one);
            EnsurePanel(interiorRoot.transform, "SuppliesRoot", new Vector2(0.04f, 0.58f), new Vector2(0.96f, 0.92f), new Color(0.28f, 0.2f, 0.14f, 0.22f));
            EnsurePanel(interiorRoot.transform, "FamilyStatusRoot", new Vector2(0.04f, 0.26f), new Vector2(0.96f, 0.54f), new Color(0.22f, 0.16f, 0.12f, 0.18f));
            EnsurePanel(interiorRoot.transform, "LuxuryCornerRoot", new Vector2(0.04f, 0.06f), new Vector2(0.96f, 0.22f), new Color(0.18f, 0.14f, 0.1f, 0.14f));

            GameObject exteriorRoot = EnsurePanel(canvasRoot.transform, "ExteriorRoot", new Vector2(0.52f, 0.18f), new Vector2(0.98f, 0.76f), new Color(0.18f, 0.32f, 0.24f, 0.9f));
            EnsureText(exteriorRoot.transform, "ExteriorText", 18, TextAnchor.UpperLeft, Vector2.zero, Vector2.one);
            EnsurePanel(exteriorRoot.transform, "SkyBand", new Vector2(0f, 0.72f), new Vector2(1f, 1f), new Color(0.28f, 0.4f, 0.52f, 0.12f));
            EnsurePanel(exteriorRoot.transform, "TerrainBand", new Vector2(0f, 0.16f), new Vector2(1f, 0.46f), new Color(0.18f, 0.26f, 0.18f, 0.12f));
            EnsurePanel(exteriorRoot.transform, "RoadBand", new Vector2(0f, 0f), new Vector2(1f, 0.14f), new Color(0.14f, 0.12f, 0.1f, 0.16f));

            GameObject campRoot = EnsurePanel(canvasRoot.transform, "CampRoot", new Vector2(0.16f, 0.2f), new Vector2(0.84f, 0.72f), new Color(0.16f, 0.12f, 0.1f, 0.95f));
            EnsureText(campRoot.transform, "CampTitle", 20, TextAnchor.UpperLeft, Vector2.zero, Vector2.one);
            EnsureButton(campRoot.transform, "ComfortButton", "舒适度过", new Vector2(0.06f, 0.08f), new Vector2(0.28f, 0.24f));
            EnsureButton(campRoot.transform, "ModestButton", "凑合度过", new Vector2(0.30f, 0.08f), new Vector2(0.52f, 0.24f));
            EnsureButton(campRoot.transform, "SimpleButton", "简单度过", new Vector2(0.54f, 0.08f), new Vector2(0.76f, 0.24f));
            EnsureButton(campRoot.transform, "RationButton", "节省食物", new Vector2(0.78f, 0.08f), new Vector2(0.94f, 0.24f));
            EnsurePanel(campRoot.transform, "CampSuppliesRoot", new Vector2(0.05f, 0.3f), new Vector2(0.95f, 0.78f), new Color(0.24f, 0.18f, 0.12f, 0.12f));

            Selection.activeGameObject = gameRoot;
            EditorSceneManager.MarkSceneDirty(gameRoot.scene);
            Debug.Log("[SceneSetupGenerator] 场景骨架已补齐：GameRoot / UICanvas / MainMenuRoot / BackdropRoot / InfoPanel / HUDRoot / NavRoot / InteriorRoot / ExteriorRoot / CampRoot，并加入补给、家庭、外景与扎营扩展占位对象。");
        }

        private static GameObject GetOrCreateRoot(string name)
        {
            GameObject root = GameObject.Find(name);
            if (root != null)
                return root;

            root = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(root, "Create " + name);
            return root;
        }

        private static void EnsureCanvas(GameObject canvasRoot)
        {
            Canvas canvas = EnsureComponent<Canvas>(canvasRoot);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = EnsureComponent<CanvasScaler>(canvasRoot);
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            EnsureComponent<GraphicRaycaster>(canvasRoot);
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindObjectOfType<EventSystem>() != null)
                return;

            GameObject eventSystem = new GameObject("EventSystem");
            Undo.RegisterCreatedObjectUndo(eventSystem, "Create EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        private static GameObject EnsurePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            GameObject panel = GetOrCreateChild(parent, name);
            RectTransform rect = EnsureComponent<RectTransform>(panel);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image image = EnsureComponent<Image>(panel);
            image.color = color;
            return panel;
        }

        private static Text EnsureText(Transform parent, string name, int fontSize, TextAnchor alignment, Vector2 anchorMin, Vector2 anchorMax)
        {
            GameObject textObject = GetOrCreateChild(parent, name);
            RectTransform rect = EnsureComponent<RectTransform>(textObject);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = new Vector2(12f, 8f);
            rect.offsetMax = new Vector2(-12f, -8f);

            Text text = EnsureComponent<Text>(textObject);
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.color = Color.white;
            return text;
        }

        private static Button EnsureButton(Transform parent, string name, string label, Vector2 anchorMin, Vector2 anchorMax)
        {
            GameObject buttonObject = EnsurePanel(parent, name, anchorMin, anchorMax, new Color(0.22f, 0.22f, 0.26f, 0.92f));
            Button button = EnsureComponent<Button>(buttonObject);
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.95f, 0.9f, 0.7f, 1f);
            button.colors = colors;

            Text labelText = EnsureText(buttonObject.transform, "Label", 18, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);
            labelText.text = label;
            return button;
        }

        private static GameObject GetOrCreateChild(Transform parent, string name)
        {
            Transform child = parent.Find(name);
            if (child != null)
                return child.gameObject;

            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Undo.RegisterCreatedObjectUndo(go, "Create " + name);
            return go;
        }

        private static T EnsureComponent<T>(GameObject gameObject) where T : Component
        {
            if (!gameObject.TryGetComponent<T>(out T component))
            {
                component = Undo.AddComponent<T>(gameObject);
            }

            return component;
        }
    }
}
