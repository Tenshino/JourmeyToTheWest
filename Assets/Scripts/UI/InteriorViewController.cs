using System.Text;
using JourneyToTheWest.Core;
using JourneyToTheWest.Data;
using UnityEngine;
using UnityEngine.UI;

namespace JourneyToTheWest.UI
{
    public class InteriorViewController : MonoBehaviour
    {
        private DayLoopManager manager;
        private GameObject root;
        private Text contentText;

        public void Initialize(DayLoopManager dayLoopManager)
        {
            manager = dayLoopManager;
            root = UIFactory.CreatePanel(transform, "InteriorRoot", new Vector2(0.02f, 0.18f), new Vector2(0.48f, 0.76f), new Color(0.36f, 0.24f, 0.16f, 0.9f));
            contentText = UIFactory.CreateText(root.transform, "InteriorText", 18, TextAnchor.UpperLeft);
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
            bool active = manager.CurrentFlowState == GameFlowState.InGame && manager.Context.CurrentView == ViewMode.Interior;
            root.SetActive(active);
            if (!root.activeSelf) return;

            var resources = manager.Resources;
            var builder = new StringBuilder();
            builder.AppendLine("车内视角：家与物资");
            builder.AppendLine();

            builder.AppendLine(GetResourceLine("面粉", resources.Flour, 0));
            builder.AppendLine(GetResourceLine("肉干", resources.Meat, 1));
            builder.AppendLine(GetResourceLine("蔬菜", resources.Vegetables, 2));
            builder.AppendLine(GetResourceLine("健康", resources.Health, 3));
            builder.AppendLine(GetResourceLine("心情", resources.Mood, 4));
            builder.AppendLine(GetResourceLine("耐力", resources.Stamina, 5));
            builder.AppendLine($"人情：{resources.Favor}");
            builder.AppendLine($"燃料：{resources.Fuel} [{ResourceVisuals.ToTierLabel(resources.Fuel)}]");
            builder.AppendLine($"工具：{resources.Tools} / 木板：{resources.Lumber} / 药物：{resources.Medicine}");
            builder.AppendLine($"疲劳：{resources.Fatigue}");
            builder.AppendLine();

            builder.AppendLine("家人状态：");
            foreach (var member in manager.FamilyMembers)
            {
                builder.AppendLine($"- {member.Name}：{member.StatusNote}（疲劳 {member.Fatigue}）");
            }
            builder.AppendLine();

            builder.AppendLine(GetLuxuryCorner());

            contentText.text = builder.ToString();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            var theme = manager.ThemeConfig;
            if (theme == null)
                return;

            var viewTheme = theme.FindViewTheme(ViewMode.Interior);
            if (viewTheme == null)
                return;

            if (theme.GlobalFont != null)
                contentText.font = theme.GlobalFont;
            contentText.fontSize = viewTheme.BodyFontSize;
            contentText.color = viewTheme.PrimaryColor;

            if (root.TryGetComponent<Image>(out var image))
                image.color = viewTheme.PanelBgColor;
        }

        private string GetResourceLine(string defaultName, int amount, int configIndex)
        {
            var configs = manager.ResourceConfigs;
            if (configs != null && configIndex < configs.Length && configs[configIndex] != null)
            {
                var rc = configs[configIndex];
                string name = string.IsNullOrEmpty(rc.ResourceName) ? defaultName : rc.ResourceName;
                string tierLabel = rc.GetTierLabel(amount);

                string tierDesc = "";
                if (rc.TierConfig != null)
                {
                    var tier = rc.TierConfig.FindTier(amount);
                    if (tier != null && !string.IsNullOrEmpty(tier.TierDescription))
                        tierDesc = $" ({tier.TierDescription})";
                }

                return $"{name}：{amount} [{tierLabel}]{tierDesc}";
            }

            return $"{defaultName}：{amount} [{ResourceVisuals.ToTierLabel(amount)}]";
        }

        private string GetLuxuryCorner()
        {
            var items = manager.ItemConfigs;
            if (items != null && items.Length > 0)
            {
                var sb = new StringBuilder();
                sb.AppendLine("奢侈品角落：");
                bool found = false;
                foreach (var item in items)
                {
                    if (item != null && item.IsLuxury)
                    {
                        sb.AppendLine($"- {item.ItemName}：{item.EffectDescription}");
                        found = true;
                    }
                }
                if (!found)
                    sb.AppendLine("（空）");
                return sb.ToString();
            }

            return "奢侈品角落：咖啡罐、旧书、玩具盒（原型文本占位）";
        }
    }
}
