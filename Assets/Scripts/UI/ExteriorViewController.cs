using System.Text;
using JourneyToTheWest.Core;
using JourneyToTheWest.Data;
using UnityEngine;
using UnityEngine.UI;

namespace JourneyToTheWest.UI
{
    public class ExteriorViewController : MonoBehaviour
    {
        private DayLoopManager manager;
        private GameObject root;
        private Text contentText;

        public void Initialize(DayLoopManager dayLoopManager)
        {
            manager = dayLoopManager;
            root = UIFactory.CreatePanel(transform, "ExteriorRoot", new Vector2(0.52f, 0.18f), new Vector2(0.98f, 0.76f), new Color(0.18f, 0.32f, 0.24f, 0.9f));
            contentText = UIFactory.CreateText(root.transform, "ExteriorText", 18, TextAnchor.UpperLeft);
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
            bool active = manager.CurrentFlowState == GameFlowState.InGame && (manager.Context.CurrentView == ViewMode.Exterior || manager.Context.CurrentView == ViewMode.Map);
            root.SetActive(active);
            if (!active) return;

            var resources = manager.Resources;
            var context = manager.Context;
            var builder = new StringBuilder();
            builder.AppendLine(context.CurrentView == ViewMode.Map ? "地图 / 路线视角" : "车外视角：旅途与环境");
            builder.AppendLine();

            builder.AppendLine($"天气：{GetWeatherLabel(context.Weather)}");
            builder.AppendLine($"地形：{GetTerrainLabel(context.Terrain)}");
            builder.AppendLine($"当前目标：{context.RouteTarget}");
            builder.AppendLine($"距离目标：{resources.DistanceToNextStop} 段");
            builder.AppendLine($"车队人情：{resources.Favor} / 燃料：{resources.Fuel} / 疲劳：{resources.Fatigue}");
            builder.AppendLine();
            builder.AppendLine(GetEnvironmentDescription(context.Terrain, context.Weather));
            builder.AppendLine();
            builder.AppendLine(GetTravelImpactSummary(context.Terrain, context.Weather));

            contentText.text = builder.ToString();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            var theme = manager.ThemeConfig;
            if (theme == null)
                return;

            var targetMode = manager.Context.CurrentView == ViewMode.Map ? ViewMode.Map : ViewMode.Exterior;
            var viewTheme = theme.FindViewTheme(targetMode);
            if (viewTheme == null)
                return;

            if (theme.GlobalFont != null)
                contentText.font = theme.GlobalFont;
            contentText.fontSize = viewTheme.BodyFontSize;
            contentText.color = viewTheme.PrimaryColor;

            if (root.TryGetComponent<Image>(out var image))
                image.color = viewTheme.PanelBgColor;
        }

        public string GetWeatherLabel(WeatherType weather)
        {
            var envConfig = manager.EnvironmentConfig;
            if (envConfig != null)
            {
                var wv = envConfig.FindWeather(weather);
                if (wv != null && !string.IsNullOrEmpty(wv.FlavorText))
                    return wv.FlavorText;
            }

            return weather switch
            {
                WeatherType.Windy => "起风",
                WeatherType.Rainy => "下雨",
                WeatherType.Snowy => "落雪",
                WeatherType.Overcast => "阴天",
                _ => "晴"
            };
        }

        private string GetTerrainLabel(TerrainType terrain)
        {
            var envConfig = manager.EnvironmentConfig;
            if (envConfig != null)
            {
                var tv = envConfig.FindTerrain(terrain);
                if (tv != null && !string.IsNullOrEmpty(tv.FlavorText))
                    return tv.FlavorText;
            }

            return terrain switch
            {
                TerrainType.Forest => "森林",
                TerrainType.Mountain => "山地",
                TerrainType.Riverside => "河边",
                TerrainType.Arid => "干旱地带",
                _ => "草原"
            };
        }

        private string GetEnvironmentDescription(TerrainType terrain, WeatherType weather)
        {
            var envConfig = manager.EnvironmentConfig;
            if (envConfig != null)
            {
                var tv = envConfig.FindTerrain(terrain);
                var wv = envConfig.FindWeather(weather);
                if (tv != null && wv != null)
                {
                    return $"{tv.FlavorText}，{wv.FlavorText}。行进速度 ×{tv.TravelSpeedMultiplier:F1}";
                }
                if (tv != null)
                {
                    return $"{tv.FlavorText}。行进速度 ×{tv.TravelSpeedMultiplier:F1}";
                }
            }

            return terrain switch
            {
                TerrainType.Forest => weather == WeatherType.Rainy ? "林间阴影更重，潮湿气息正在靠近车队。" : "道路在林间收窄，树影压低了天光。",
                TerrainType.Mountain => "山路颠簸，车轮与牲口都承受着额外压力。",
                TerrainType.Riverside => "沿河而行，水声和更密的草地让人短暂安心。",
                TerrainType.Arid => "风沙卷过道路，空气里满是干燥和疲惫。",
                _ => "草原缓慢展开，车队仍在朝西前进。"
            };
        }

        private string GetTravelImpactSummary(TerrainType terrain, WeatherType weather)
        {
            var builder = new StringBuilder();
            builder.Append("今日环境影响：");

            switch (terrain)
            {
                case TerrainType.Forest:
                    builder.Append("更容易捡到木料和燃料。 ");
                    break;
                case TerrainType.Mountain:
                    builder.Append("耐力与疲劳压力更高。 ");
                    break;
                case TerrainType.Riverside:
                    builder.Append("更容易缓和人情并顺手补到一点食材。 ");
                    break;
                case TerrainType.Arid:
                    builder.Append("口粮和体力消耗更快。 ");
                    break;
                default:
                    builder.Append("环境平稳，偶尔能捡到干草。 ");
                    break;
            }

            switch (weather)
            {
                case WeatherType.Rainy:
                    builder.Append("雨天会压低燃料储备。 ");
                    break;
                case WeatherType.Snowy:
                    builder.Append("落雪会增加口粮与耐力消耗。 ");
                    break;
                case WeatherType.Windy:
                    builder.Append("起风会增加疲劳。 ");
                    break;
                case WeatherType.Overcast:
                    builder.Append("阴天容易让车队气氛变闷。 ");
                    break;
                default:
                    builder.Append("晴天更利于稳定士气。 ");
                    break;
            }

            return builder.ToString();
        }
    }
}
