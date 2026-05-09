using System;
using System.Collections.Generic;
using JourneyToTheWest.Data;
using UnityEngine;
using Random = UnityEngine.Random;

namespace JourneyToTheWest.Systems
{
    public class EventSystem
    {
        private readonly List<EventConfig> eventPool = new List<EventConfig>();

        public void SetConfigs(IEnumerable<EventConfig> configs)
        {
            eventPool.Clear();
            if (configs == null)
            {
                return;
            }

            foreach (var config in configs)
            {
                if (config != null)
                {
                    eventPool.Add(config);
                }
            }
        }

        public EventResolution ResolveEvent(string sourceId, ResourceState resources, DayContext context, ActionType? actionType = null)
        {
            EventConfig selected = SelectEvent(sourceId, resources, context, actionType);
            if (selected != null)
            {
                return ApplyConfiguredEvent(selected, sourceId, resources);
            }

            return BuildFallbackEvent(sourceId, resources, context, actionType);
        }

        private EventConfig SelectEvent(string sourceId, ResourceState resources, DayContext context, ActionType? actionType)
        {
            var matches = new List<EventConfig>();
            int highestPriority = int.MinValue;

            foreach (var config in eventPool)
            {
                if (!MatchesConfig(config, sourceId, resources, context, actionType))
                {
                    continue;
                }

                if (config.Priority > highestPriority)
                {
                    highestPriority = config.Priority;
                    matches.Clear();
                }

                if (config.Priority == highestPriority)
                {
                    matches.Add(config);
                }
            }

            if (matches.Count == 0)
            {
                return null;
            }

            int totalWeight = 0;
            foreach (var match in matches)
            {
                totalWeight += Mathf.Max(1, match.Weight);
            }

            int roll = Random.Range(0, totalWeight);
            foreach (var match in matches)
            {
                roll -= Mathf.Max(1, match.Weight);
                if (roll < 0)
                {
                    return match;
                }
            }

            return matches[matches.Count - 1];
        }

        private static bool MatchesConfig(EventConfig config, string sourceId, ResourceState resources, DayContext context, ActionType? actionType)
        {
            if (config == null || resources == null || context == null)
            {
                return false;
            }

            if (!MatchesSource(config.TriggerSourceIds, sourceId))
            {
                return false;
            }

            if (config.LimitByTerrain && context.Terrain != config.RequiredTerrain)
            {
                return false;
            }

            if (config.LimitByWeather && context.Weather != config.RequiredWeather)
            {
                return false;
            }

            if (config.LimitByPhase && context.CurrentPhase != config.RequiredPhase)
            {
                return false;
            }

            if (config.LimitByView && context.CurrentView != config.RequiredView)
            {
                return false;
            }

            if (config.LimitByAction && (!actionType.HasValue || actionType.Value != config.RequiredAction))
            {
                return false;
            }

            return MatchesRange(resources.Favor, config.MinFavor, config.MaxFavor)
                && MatchesRange(resources.Mood, config.MinMood, config.MaxMood)
                && MatchesRange(resources.Health, config.MinHealth, config.MaxHealth)
                && MatchesRange(resources.Stamina, config.MinStamina, config.MaxStamina)
                && MatchesRange(resources.Fatigue, config.MinFatigue, config.MaxFatigue)
                && MatchesRange(resources.Fuel, config.MinFuel, config.MaxFuel);
        }

        private static bool MatchesSource(string sourceList, string sourceId)
        {
            string requestedSource = string.IsNullOrWhiteSpace(sourceId) ? EventSourceIds.Any : sourceId.Trim();
            if (string.IsNullOrWhiteSpace(sourceList))
            {
                return false;
            }

            string[] tokens = sourceList.Split(new[] { ',', ';', '|', '/' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string token in tokens)
            {
                string normalized = token.Trim();
                if (normalized.Equals(EventSourceIds.Any, StringComparison.OrdinalIgnoreCase)
                    || normalized.Equals(requestedSource, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool MatchesRange(int value, int min, int max)
        {
            if (min >= 0 && value < min)
            {
                return false;
            }

            if (max >= 0 && value > max)
            {
                return false;
            }

            return true;
        }

        private static EventResolution ApplyConfiguredEvent(EventConfig config, string sourceId, ResourceState resources)
        {
            ApplyDelta(resources, ref resources.Flour, config.FlourDelta);
            ApplyDelta(resources, ref resources.Meat, config.MeatDelta);
            ApplyDelta(resources, ref resources.Vegetables, config.VegetablesDelta);
            ApplyDelta(resources, ref resources.Health, config.HealthDelta);
            ApplyDelta(resources, ref resources.Mood, config.MoodDelta);
            ApplyDelta(resources, ref resources.Stamina, config.StaminaDelta);
            ApplyDelta(resources, ref resources.Favor, config.FavorDelta);
            ApplyDelta(resources, ref resources.Fuel, config.FuelDelta);
            ApplyDelta(resources, ref resources.Tools, config.ToolsDelta);
            ApplyDelta(resources, ref resources.Lumber, config.LumberDelta);
            ApplyDelta(resources, ref resources.Medicine, config.MedicineDelta);
            ApplyDelta(resources, ref resources.Fatigue, config.FatigueDelta);

            var resolution = new EventResolution
            {
                SourceId = string.IsNullOrWhiteSpace(sourceId) ? EventSourceIds.Any : sourceId,
                EventId = string.IsNullOrWhiteSpace(config.EventId) ? config.name : config.EventId,
                EventName = string.IsNullOrWhiteSpace(config.EventName) ? config.name : config.EventName,
                Description = config.Description,
                Summary = string.IsNullOrWhiteSpace(config.ResultSummary) ? "事件发生，但暂时没有额外结果摘要。" : config.ResultSummary,
                Alert = string.IsNullOrWhiteSpace(config.AlertText) ? config.ResultSummary : config.AlertText
            };

            AddEffectLine(resolution.AppliedEffects, "面粉", config.FlourDelta);
            AddEffectLine(resolution.AppliedEffects, "肉", config.MeatDelta);
            AddEffectLine(resolution.AppliedEffects, "蔬菜", config.VegetablesDelta);
            AddEffectLine(resolution.AppliedEffects, "健康", config.HealthDelta);
            AddEffectLine(resolution.AppliedEffects, "心情", config.MoodDelta);
            AddEffectLine(resolution.AppliedEffects, "耐力", config.StaminaDelta);
            AddEffectLine(resolution.AppliedEffects, "人情", config.FavorDelta);
            AddEffectLine(resolution.AppliedEffects, "燃料", config.FuelDelta);
            AddEffectLine(resolution.AppliedEffects, "工具", config.ToolsDelta);
            AddEffectLine(resolution.AppliedEffects, "木板", config.LumberDelta);
            AddEffectLine(resolution.AppliedEffects, "药物", config.MedicineDelta);
            AddEffectLine(resolution.AppliedEffects, "疲劳", config.FatigueDelta);

            if (!string.IsNullOrWhiteSpace(config.ResourceEffectNote))
            {
                resolution.AppliedEffects.Add(config.ResourceEffectNote.Trim());
            }

            if (!string.IsNullOrWhiteSpace(config.MoodEffectNote))
            {
                resolution.AppliedEffects.Add(config.MoodEffectNote.Trim());
            }

            return resolution;
        }

        private static EventResolution BuildFallbackEvent(string sourceId, ResourceState resources, DayContext context, ActionType? actionType)
        {
            string normalizedSource = string.IsNullOrWhiteSpace(sourceId) ? EventSourceIds.Any : sourceId.Trim();
            return normalizedSource switch
            {
                EventSourceIds.Camp => BuildCampFallback(resources, actionType),
                EventSourceIds.Interior => BuildInteriorFallback(resources, context),
                EventSourceIds.Travel => BuildTravelFallback(resources, context),
                _ => BuildGenericFallback(normalizedSource, resources, context)
            };
        }

        private static EventResolution BuildTravelFallback(ResourceState resources, DayContext context)
        {
            string summary;
            if (context.Terrain == TerrainType.Riverside)
            {
                summary = resources.Favor >= 60
                    ? "沿河而行时，旁边车队愿意分享消息和水草，人情也暖了起来。"
                    : "沿河而行，补给希望增加，车队心情略有缓和。";
            }
            else if (context.Terrain == TerrainType.Forest)
            {
                summary = resources.Lumber >= 5
                    ? "林边顺手捡回一些可烧的枝木，今晚总算不必太担心火堆。"
                    : "林间道路变窄，但也让你们顺手收拢了一点木料。";
            }
            else if (context.Terrain == TerrainType.Mountain)
            {
                summary = resources.Fatigue >= 7
                    ? "山路又陡又颠，连抱怨声都变得更低更沉。"
                    : "山路颠簸，车轮与牲口都承受了更大压力。";
            }
            else if (context.Terrain == TerrainType.Arid)
            {
                summary = resources.Fuel <= 1
                    ? "风沙把最后那点干草也吹得散乱，今晚取暖会更难。"
                    : "干热让口粮和力气都耗得更快，大家明显沉默了些。";
            }
            else if (context.Weather == WeatherType.Rainy)
            {
                summary = "雨气压低了前路，好在你们还勉强护住了物资。";
            }
            else if (context.Weather == WeatherType.Snowy)
            {
                summary = "落雪让脚程慢了下来，所有人都更惦记夜里的火。";
            }
            else if (resources.Mood <= 4)
            {
                summary = "车里传来低声抱怨，大家显然都累了。";
            }
            else if (resources.Favor <= 25)
            {
                summary = "隔壁车的人态度冷了些，看来最近的人情往来并不顺。";
            }
            else
            {
                summary = "道路平稳，车队保持速度。";
            }

            return new EventResolution
            {
                SourceId = EventSourceIds.Travel,
                EventId = "fallback.travel",
                EventName = "沿途见闻",
                Summary = summary,
                Alert = summary
            };
        }

        private static EventResolution BuildCampFallback(ResourceState resources, ActionType? actionType)
        {
            string summary = actionType switch
            {
                ActionType.ComfortableCamp => resources.Fuel <= 0
                    ? "你们尽力把晚餐做得像样些，但火力不足，舒适感终究差了一截。"
                    : "晚餐热气腾腾，家人的表情明显轻松了许多，连车队气氛都缓和了。",
                ActionType.ModestCamp => resources.Medicine > 0 && resources.Health <= 6
                    ? "这一夜不算宽裕，但你们还用上了一点药物，总算把状况稳住。"
                    : "这一夜不算宽裕，但至少还能安稳休息。",
                ActionType.SimpleCamp => resources.Fatigue >= 7
                    ? "大家吃得简单又匆忙，疲惫感并没有真正退下去。"
                    : "大家吃得简单，沉默明显比平时更多。",
                ActionType.RationCamp => resources.Favor <= 30
                    ? "你强行节省口粮，夜里的气氛变得僵硬，连邻近车队都不愿多说话。"
                    : "你强行节省口粮，夜里的气氛变得有些僵硬。",
                _ => "夜色降下，营火旁暂时恢复了平静。"
            };

            return new EventResolution
            {
                SourceId = EventSourceIds.Camp,
                EventId = "fallback.camp",
                EventName = "营火夜色",
                Summary = summary,
                Alert = summary
            };
        }

        private static EventResolution BuildInteriorFallback(ResourceState resources, DayContext context)
        {
            string summary;
            if (resources.Fatigue >= 7)
            {
                summary = "车内的呼吸声都显得沉重，所有人都需要更像样的休息。";
            }
            else if (resources.Favor <= 30)
            {
                summary = "车里谈起别家车队时，语气明显多了些顾虑和迟疑。";
            }
            else if (context.CurrentPhase == DayPhase.Morning)
            {
                summary = "晨光透过车帘照进来，家人正一边整理行李一边商量今天的安排。";
            }
            else
            {
                summary = "车内的物资和低声交谈，让这段旅途暂时有了点安定感。";
            }

            return new EventResolution
            {
                SourceId = EventSourceIds.Interior,
                EventId = "fallback.interior",
                EventName = "车内片刻",
                Summary = summary,
                Alert = summary
            };
        }

        private static EventResolution BuildGenericFallback(string sourceId, ResourceState resources, DayContext context)
        {
            string summary = $"{sourceId} 来源暂时没有专属事件，系统回退为通用旅途反馈。";
            if (resources.Fatigue >= 7)
            {
                summary = "这段经历让队伍显得更疲惫了，最好尽快安排缓和节奏的内容。";
            }
            else if (context.Weather == WeatherType.Rainy || context.Weather == WeatherType.Snowy)
            {
                summary = "环境并不轻松，但队伍还是勉强稳住了阵脚。";
            }

            return new EventResolution
            {
                SourceId = sourceId,
                EventId = $"fallback.{sourceId}",
                EventName = "旅途杂感",
                Summary = summary,
                Alert = summary
            };
        }

        private static void ApplyDelta(ResourceState resources, ref int field, int delta)
        {
            if (resources == null || delta == 0)
            {
                return;
            }

            field += delta;
        }

        private static void AddEffectLine(List<string> lines, string label, int delta)
        {
            if (lines == null || delta == 0)
            {
                return;
            }

            string sign = delta > 0 ? "+" : string.Empty;
            lines.Add($"{label} {sign}{delta}");
        }
    }
}
