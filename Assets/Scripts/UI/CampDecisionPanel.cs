using JourneyToTheWest.Core;
using JourneyToTheWest.Data;
using UnityEngine;
using UnityEngine.UI;

namespace JourneyToTheWest.UI
{
    public class CampDecisionPanel : MonoBehaviour
    {
        private DayLoopManager manager;
        private GameObject root;
        private Text titleText;

        public void Initialize(DayLoopManager dayLoopManager)
        {
            manager = dayLoopManager;
            root = UIFactory.CreatePanel(transform, "CampRoot", new Vector2(0.16f, 0.2f), new Vector2(0.84f, 0.72f), new Color(0.16f, 0.12f, 0.1f, 0.95f));
            titleText = UIFactory.CreateText(root.transform, "CampTitle", 20, TextAnchor.UpperLeft);

            UIFactory.CreateButton(root.transform, "ComfortButton", "舒适度过", new Vector2(0.06f, 0.08f), new Vector2(0.28f, 0.24f)).onClick.AddListener(() => manager.ResolveCamp(ActionType.ComfortableCamp));
            UIFactory.CreateButton(root.transform, "ModestButton", "凑合度过", new Vector2(0.30f, 0.08f), new Vector2(0.52f, 0.24f)).onClick.AddListener(() => manager.ResolveCamp(ActionType.ModestCamp));
            UIFactory.CreateButton(root.transform, "SimpleButton", "简单度过", new Vector2(0.54f, 0.08f), new Vector2(0.76f, 0.24f)).onClick.AddListener(() => manager.ResolveCamp(ActionType.SimpleCamp));
            UIFactory.CreateButton(root.transform, "RationButton", "节省食物", new Vector2(0.78f, 0.08f), new Vector2(0.94f, 0.24f)).onClick.AddListener(() => manager.ResolveCamp(ActionType.RationCamp));
        }

        public void SetVisible(bool visible)
        {
            if (root != null)
            {
                root.SetActive(visible);
            }
        }

        public void Refresh()
        {
            bool active = manager.CurrentFlowState == GameFlowState.InGame && (manager.Context.CurrentView == ViewMode.Camp || manager.Context.CurrentPhase == DayPhase.Dusk);
            root.SetActive(active);
            if (!active)
            {
                return;
            }

            var resources = manager.Resources;
            titleText.text = "黄昏扎营\n\n今日如何度过夜晚？\n\n"
                + $"当前资源：面粉 {resources.Flour} / 肉 {resources.Meat} / 蔬菜 {resources.Vegetables} / 燃料 {resources.Fuel}\n"
                + $"补给储备：工具 {resources.Tools} / 木板 {resources.Lumber} / 药物 {resources.Medicine} / 人情 {resources.Favor}\n"
                + $"当前状态：健康 {resources.Health} / 心情 {resources.Mood} / 耐力 {resources.Stamina} / 疲劳 {resources.Fatigue}\n\n"
                + "舒适度过：消耗更多燃料与食材，恢复心情、耐力并缓解疲劳\n"
                + "凑合度过：中消耗，保持稳定\n"
                + "简单度过：少量消耗，但恢复有限\n"
                + "节省食物：极低消耗，但最容易伤到情绪与人情";

            ApplyTheme();
        }

        private void ApplyTheme()
        {
            var theme = manager.ThemeConfig;
            if (theme == null)
                return;

            var viewTheme = theme.FindViewTheme(ViewMode.Camp);
            if (viewTheme == null)
                return;

            if (theme.GlobalFont != null)
                titleText.font = theme.GlobalFont;
            titleText.fontSize = viewTheme.BodyFontSize;
            titleText.color = viewTheme.PrimaryColor;

            if (root.TryGetComponent<Image>(out var image))
                image.color = viewTheme.PanelBgColor;
        }
    }
}
