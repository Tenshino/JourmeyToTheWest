using JourneyToTheWest.Core;
using JourneyToTheWest.Data;
using UnityEngine;
using UnityEngine.UI;

namespace JourneyToTheWest.UI
{
    public class MainMenuController : MonoBehaviour
    {
        private DayLoopManager manager;
        private GameObject root;
        private GameObject backdropRoot;
        private GameObject mainPanel;
        private GameObject infoPanel;
        private GameObject difficultyPanel;
        private GameObject settingsPanel;
        private Text titleText;
        private Text subtitleText;
        private Text infoText;
        private Text settingsText;
        private Button continueButton;

        public void Initialize(DayLoopManager dayLoopManager)
        {
            manager = dayLoopManager;

            root = UIFactory.CreatePanel(transform, "MainMenuRoot", Vector2.zero, Vector2.one, new Color(0.03f, 0.025f, 0.02f, 0.96f));
            backdropRoot = UIFactory.CreatePanel(root.transform, "BackdropRoot", Vector2.zero, Vector2.one, new Color(0.07f, 0.05f, 0.04f, 0.28f));
            ConfigureBackdrop();

            mainPanel = UIFactory.CreatePanel(root.transform, "MainPanel", new Vector2(0.34f, 0.16f), new Vector2(0.66f, 0.84f), new Color(0.14f, 0.1f, 0.08f, 0.95f));
            titleText = UIFactory.CreateText(mainPanel.transform, "TitleText", 34, TextAnchor.UpperCenter);
            subtitleText = UIFactory.CreateText(mainPanel.transform, "SubtitleText", 17, TextAnchor.UpperCenter);
            ConfigureTextRect(titleText.rectTransform, new Vector2(0.08f, 0.78f), new Vector2(0.92f, 0.96f), new Vector2(0f, 0f), new Vector2(0f, 0f));
            ConfigureTextRect(subtitleText.rectTransform, new Vector2(0.12f, 0.69f), new Vector2(0.88f, 0.78f), new Vector2(0f, 0f), new Vector2(0f, 0f));

            UIFactory.CreateButton(mainPanel.transform, "StartGameButton", "开始游戏", new Vector2(0.16f, 0.5f), new Vector2(0.84f, 0.6f)).onClick.AddListener(OpenDifficultySelection);
            continueButton = UIFactory.CreateButton(mainPanel.transform, "ContinueGameButton", "继续游戏", new Vector2(0.16f, 0.37f), new Vector2(0.84f, 0.47f));
            continueButton.onClick.AddListener(manager.ContinueSavedGame);
            UIFactory.CreateButton(mainPanel.transform, "SettingsButton", "设置", new Vector2(0.16f, 0.24f), new Vector2(0.84f, 0.34f)).onClick.AddListener(OpenSettings);
            UIFactory.CreateButton(mainPanel.transform, "ExitButton", "退出", new Vector2(0.16f, 0.11f), new Vector2(0.84f, 0.21f)).onClick.AddListener(manager.ExitGame);

            infoPanel = UIFactory.CreatePanel(root.transform, "InfoPanel", new Vector2(0.03f, 0.03f), new Vector2(0.33f, 0.17f), new Color(0.09f, 0.07f, 0.06f, 0.85f));
            infoText = UIFactory.CreateText(infoPanel.transform, "InfoText", 16, TextAnchor.LowerLeft);
            ConfigureTextRect(infoText.rectTransform, new Vector2(0.04f, 0.12f), new Vector2(0.96f, 0.88f), new Vector2(0f, 0f), new Vector2(0f, 0f));

            difficultyPanel = UIFactory.CreatePanel(root.transform, "DifficultyPanel", new Vector2(0.3f, 0.16f), new Vector2(0.7f, 0.84f), new Color(0.14f, 0.1f, 0.08f, 0.97f));
            var difficultyTitle = UIFactory.CreateText(difficultyPanel.transform, "DifficultyTitle", 30, TextAnchor.UpperCenter);
            difficultyTitle.text = "选择难度";
            ConfigureTextRect(difficultyTitle.rectTransform, new Vector2(0.08f, 0.8f), new Vector2(0.92f, 0.94f), Vector2.zero, Vector2.zero);
            var difficultyInfo = UIFactory.CreateText(difficultyPanel.transform, "DifficultyInfo", 18, TextAnchor.UpperLeft);
            difficultyInfo.text = "简单：资源更充足，家人更多，适合先熟悉旅途节奏。\n\n普通：推荐默认体验，资源与风险较为平衡。\n\n困难：资源紧张、队伍更精简，更考验每日决策。";
            ConfigureTextRect(difficultyInfo.rectTransform, new Vector2(0.12f, 0.46f), new Vector2(0.88f, 0.76f), Vector2.zero, Vector2.zero);
            UIFactory.CreateButton(difficultyPanel.transform, "EasyButton", "简单", new Vector2(0.18f, 0.31f), new Vector2(0.82f, 0.4f)).onClick.AddListener(() => manager.StartNewGame(DifficultyLevel.Easy));
            UIFactory.CreateButton(difficultyPanel.transform, "NormalButton", "普通", new Vector2(0.18f, 0.2f), new Vector2(0.82f, 0.29f)).onClick.AddListener(() => manager.StartNewGame(DifficultyLevel.Normal));
            UIFactory.CreateButton(difficultyPanel.transform, "HardButton", "困难", new Vector2(0.18f, 0.09f), new Vector2(0.82f, 0.18f)).onClick.AddListener(() => manager.StartNewGame(DifficultyLevel.Hard));
            UIFactory.CreateButton(difficultyPanel.transform, "BackButton", "返回", new Vector2(0.18f, 0.01f), new Vector2(0.82f, 0.08f)).onClick.AddListener(ShowMainPanel);

            settingsPanel = UIFactory.CreatePanel(root.transform, "SettingsPanel", new Vector2(0.3f, 0.2f), new Vector2(0.7f, 0.8f), new Color(0.14f, 0.1f, 0.08f, 0.97f));
            var settingsTitle = UIFactory.CreateText(settingsPanel.transform, "SettingsTitle", 30, TextAnchor.UpperCenter);
            settingsTitle.text = "设置";
            ConfigureTextRect(settingsTitle.rectTransform, new Vector2(0.08f, 0.78f), new Vector2(0.92f, 0.94f), Vector2.zero, Vector2.zero);
            settingsText = UIFactory.CreateText(settingsPanel.transform, "SettingsText", 18, TextAnchor.UpperLeft);
            ConfigureTextRect(settingsText.rectTransform, new Vector2(0.1f, 0.28f), new Vector2(0.9f, 0.7f), Vector2.zero, Vector2.zero);
            UIFactory.CreateButton(settingsPanel.transform, "CloseSettingsButton", "返回", new Vector2(0.18f, 0.06f), new Vector2(0.82f, 0.16f)).onClick.AddListener(ShowMainPanel);

            ShowMainPanel();
        }

        public void ShowMenu(bool hasSave)
        {
            if (root != null)
            {
                root.SetActive(true);
            }

            ShowMainPanel();
            continueButton.interactable = hasSave;
            titleText.text = "西风之旅";
            subtitleText.text = "拖家带口，沿着风与尘继续西行";
            infoText.text = hasSave
                ? "左下角更适合放状态提示。\n当前检测到可继续的旅途存档。\n点击“继续游戏”将载入最近一次自动存档。"
                : "左下角更适合放状态提示。\n当前还没有存档。\n点击“开始游戏”进入难度选择。";
            settingsText.text = "当前设置面板先作为占位入口。\n后续适合接入音量、主题、文字大小与操作偏好。\n\n建议先保留这个面板结构，后面再逐项接功能。";
            ApplyTheme();
        }

        public void HideMenu()
        {
            if (root != null)
            {
                root.SetActive(false);
            }
        }

        private void OpenDifficultySelection()
        {
            mainPanel.SetActive(false);
            infoPanel.SetActive(false);
            settingsPanel.SetActive(false);
            difficultyPanel.SetActive(true);
            ApplyTheme();
        }

        private void OpenSettings()
        {
            mainPanel.SetActive(false);
            infoPanel.SetActive(false);
            difficultyPanel.SetActive(false);
            settingsPanel.SetActive(true);
            ApplyTheme();
        }

        private void ShowMainPanel()
        {
            mainPanel.SetActive(true);
            infoPanel.SetActive(true);
            difficultyPanel.SetActive(false);
            settingsPanel.SetActive(false);
            ApplyTheme();
        }

        private void ConfigureBackdrop()
        {
            var topGlow = UIFactory.CreatePanel(backdropRoot.transform, "TopGlow", new Vector2(0.18f, 0.72f), new Vector2(0.82f, 0.96f), new Color(0.32f, 0.22f, 0.14f, 0.14f));
            var horizonBand = UIFactory.CreatePanel(backdropRoot.transform, "HorizonBand", new Vector2(0f, 0.18f), new Vector2(1f, 0.34f), new Color(0.17f, 0.11f, 0.07f, 0.22f));
            var floorShade = UIFactory.CreatePanel(backdropRoot.transform, "FloorShade", new Vector2(0f, 0f), new Vector2(1f, 0.12f), new Color(0f, 0f, 0f, 0.18f));
            topGlow.transform.SetAsFirstSibling();
            horizonBand.transform.SetAsFirstSibling();
            floorShade.transform.SetAsFirstSibling();
        }

        private void ApplyTheme()
        {
            if (manager == null || manager.ThemeConfig == null)
            {
                return;
            }

            var theme = manager.ThemeConfig;
            if (theme.GlobalFont != null)
            {
                ApplyFontRecursive(root.transform, theme.GlobalFont);
            }

            var exteriorTheme = theme.FindViewTheme(ViewMode.Exterior);
            if (exteriorTheme != null)
            {
                ApplyPanelColor(mainPanel, exteriorTheme.PanelBgColor, 0.94f);
                ApplyPanelColor(difficultyPanel, exteriorTheme.PanelBgColor, 0.97f);
                ApplyPanelColor(settingsPanel, exteriorTheme.PanelBgColor, 0.97f);
                ApplyPanelColor(infoPanel, exteriorTheme.SecondaryColor, 0.55f);
                titleText.color = exteriorTheme.PrimaryColor;
                subtitleText.color = theme.NeutralColor;
                infoText.color = Color.white;
            }
        }

        private static void ConfigureTextRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }

        private static void ApplyPanelColor(GameObject target, Color sourceColor, float alpha)
        {
            if (target == null || !target.TryGetComponent<Image>(out var image))
            {
                return;
            }

            image.color = new Color(sourceColor.r, sourceColor.g, sourceColor.b, alpha);
        }

        private static void ApplyFontRecursive(Transform current, Font font)
        {
            if (current == null || font == null)
            {
                return;
            }

            if (current.TryGetComponent<Text>(out var text))
            {
                text.font = font;
            }

            for (int i = 0; i < current.childCount; i++)
            {
                ApplyFontRecursive(current.GetChild(i), font);
            }
        }
    }
}
