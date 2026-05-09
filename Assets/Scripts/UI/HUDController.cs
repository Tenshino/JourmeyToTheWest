using JourneyToTheWest.Core;
using JourneyToTheWest.Data;
using UnityEngine;
using UnityEngine.UI;

namespace JourneyToTheWest.UI
{
    public class HUDController : MonoBehaviour
    {
        private DayLoopManager manager;
        private GameObject root;
        private GameObject navRoot;
        private Text headerText;
        private Text logText;
        private Text alertText;

        public void Initialize(DayLoopManager dayLoopManager)
        {
            manager = dayLoopManager;
            root = UIFactory.CreatePanel(transform, "HUDRoot", new Vector2(0f, 0.78f), new Vector2(1f, 1f), new Color(0.1f, 0.08f, 0.07f, 0.78f));
            headerText = UIFactory.CreateText(root.transform, "HeaderText", 22, TextAnchor.UpperLeft);
            logText = UIFactory.CreateText(root.transform, "LogText", 16, TextAnchor.MiddleLeft);
            alertText = UIFactory.CreateText(root.transform, "AlertText", 16, TextAnchor.LowerLeft);

            navRoot = UIFactory.CreatePanel(transform, "NavRoot", new Vector2(0f, 0f), new Vector2(1f, 0.14f), new Color(0.08f, 0.08f, 0.1f, 0.88f));

            UIFactory.CreateButton(navRoot.transform, "InteriorButton", "车内", new Vector2(0.02f, 0.15f), new Vector2(0.16f, 0.85f)).onClick.AddListener(() => manager.SwitchView(ViewMode.Interior));
            UIFactory.CreateButton(navRoot.transform, "ExteriorButton", "车外", new Vector2(0.18f, 0.15f), new Vector2(0.32f, 0.85f)).onClick.AddListener(() => manager.SwitchView(ViewMode.Exterior));
            UIFactory.CreateButton(navRoot.transform, "MapButton", "地图", new Vector2(0.34f, 0.15f), new Vector2(0.48f, 0.85f)).onClick.AddListener(() => manager.SwitchView(ViewMode.Map));
            UIFactory.CreateButton(navRoot.transform, "TravelButton", "继续赶路到黄昏", new Vector2(0.62f, 0.12f), new Vector2(0.98f, 0.88f)).onClick.AddListener(manager.ContinueTravelToDusk);
        }

        public void SetVisible(bool visible)
        {
            if (root != null)
            {
                root.SetActive(visible);
            }

            if (navRoot != null)
            {
                navRoot.SetActive(visible);
            }
        }

        public void Refresh()
        {
            if (manager.CurrentFlowState != GameFlowState.InGame)
            {
                SetVisible(false);
                return;
            }

            SetVisible(true);
            var resources = manager.Resources;
            var context = manager.Context;
            headerText.text = $"第 {resources.DayCount} 天  {resources.MonthLabel}  {GetPhaseLabel(context.CurrentPhase)}  {GetWeatherLabel(context.Weather)}  {GetTerrainLabel(context.Terrain)}  {GetDifficultyLabel(manager.CurrentDifficulty)}";

            string eventLine = string.IsNullOrWhiteSpace(context.CurrentEventName)
                ? "当前事件：无"
                : $"当前事件：{context.CurrentEventName} [{context.CurrentEventSourceId}]";
            string eventSummary = string.IsNullOrWhiteSpace(context.CurrentEventSummary)
                ? "事件摘要：暂无"
                : $"事件摘要：{context.CurrentEventSummary}";

            logText.text = $"目标：{context.RouteTarget}\n日志：{context.LastLog}\n{eventLine}\n{eventSummary}";
            alertText.text = $"警告 / 提示：{context.CurrentAlert}\n面粉 {resources.Flour} / 燃料 {resources.Fuel} / 人情 {resources.Favor} / 疲劳 {resources.Fatigue}\n工具 {resources.Tools} / 木板 {resources.Lumber} / 药物 {resources.Medicine}";
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            var theme = manager.ThemeConfig;
            if (theme == null)
                return;

            var viewTheme = theme.FindViewTheme(manager.Context.CurrentView);
            ApplyPanelImage(root, viewTheme != null ? viewTheme.PanelBgColor : new Color(0.1f, 0.08f, 0.07f, 0.78f));
            ApplyPanelImage(navRoot, viewTheme != null ? viewTheme.SecondaryColor : new Color(0.08f, 0.08f, 0.1f, 0.88f), 0.88f);

            ApplyTextStyle(headerText, theme, viewTheme != null ? viewTheme.TitleFontSize : 22, viewTheme != null ? viewTheme.PrimaryColor : Color.white);
            ApplyTextStyle(logText, theme, viewTheme != null ? viewTheme.BodyFontSize : 16, Color.white);
            ApplyTextStyle(alertText, theme, viewTheme != null ? viewTheme.BodyFontSize : 16, theme.NeutralColor);
        }

        private void ApplyPanelImage(GameObject target, Color color, float? alphaOverride = null)
        {
            if (target == null || !target.TryGetComponent<Image>(out var image))
                return;

            image.color = alphaOverride.HasValue
                ? new Color(color.r, color.g, color.b, alphaOverride.Value)
                : color;
        }

        private void ApplyTextStyle(Text text, UIThemeConfig theme, int fontSize, Color color)
        {
            if (text == null)
                return;

            if (theme.GlobalFont != null)
                text.font = theme.GlobalFont;
            text.fontSize = fontSize;
            text.color = color;
        }

        private string GetPhaseLabel(DayPhase phase)
        {
            return phase switch
            {
                DayPhase.Morning => "早晨",
                DayPhase.Daytime => "白天",
                DayPhase.Dusk => "黄昏",
                _ => "夜晚"
            };
        }

        private string GetTerrainLabel(TerrainType terrain)
        {
            return terrain switch
            {
                TerrainType.Forest => "森林道路",
                TerrainType.Mountain => "山地道路",
                TerrainType.Riverside => "河边道路",
                TerrainType.Arid => "干旱道路",
                _ => "草原道路"
            };
        }

        private string GetWeatherLabel(WeatherType weather)
        {
            return weather switch
            {
                WeatherType.Windy => "起风",
                WeatherType.Rainy => "下雨",
                WeatherType.Snowy => "落雪",
                WeatherType.Overcast => "阴天",
                _ => "晴"
            };
        }

        private string GetDifficultyLabel(DifficultyLevel difficulty)
        {
            return difficulty switch
            {
                DifficultyLevel.Easy => "简单",
                DifficultyLevel.Hard => "困难",
                _ => "普通"
            };
        }
    }
}
