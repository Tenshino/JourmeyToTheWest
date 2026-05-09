using JourneyToTheWest.Data;

namespace JourneyToTheWest.Systems
{
    public class ActionSystem
    {
        private readonly ResourceSystem resourceSystem;
        private readonly EventSystem eventSystem;
        private readonly FamilySystem familySystem;

        public ActionSystem(ResourceSystem resourceSystem, EventSystem eventSystem, FamilySystem familySystem)
        {
            this.resourceSystem = resourceSystem;
            this.eventSystem = eventSystem;
            this.familySystem = familySystem;
        }

        public DayReport ResolveTravel(ResourceState resources, DayContext context)
        {
            resourceSystem.ConsumeTravelCost(resources, context.Terrain, context.Weather);
            resourceSystem.ApplyTravelFindings(resources, context.Terrain, context.Weather);
            resources.DistanceToNextStop = resources.DistanceToNextStop > 0 ? resources.DistanceToNextStop - 1 : 0;

            EventResolution travelEvent = eventSystem.ResolveEvent(EventSourceIds.Travel, resources, context, ActionType.ContinueTravel);
            resourceSystem.Clamp(resources);
            familySystem.UpdateFamilyStates(resources);

            var report = new DayReport
            {
                Summary = $"你们继续赶路直到黄昏，距离目标还剩 {resources.DistanceToNextStop} 段路程。",
                TriggeredEvent = travelEvent
            };

            AppendEventResolution(report, travelEvent);
            report.EventLogs.Add(familySystem.GetHighestPriorityAlert(resources));
            return report;
        }

        public DayReport ResolveCamp(ResourceState resources, DayContext context, ActionType actionType)
        {
            resourceSystem.ApplyCampAction(resources, actionType);
            EventResolution campEvent = eventSystem.ResolveEvent(EventSourceIds.Camp, resources, context, actionType);
            resourceSystem.Clamp(resources);
            familySystem.UpdateFamilyStates(resources);

            var report = new DayReport
            {
                Summary = "夜晚结算完成，车队准备迎接新一天。",
                TriggeredEvent = campEvent
            };

            AppendEventResolution(report, campEvent);
            report.EventLogs.Add(familySystem.GetHighestPriorityAlert(resources));
            return report;
        }

        public DayReport ResolveDynamicEvent(ResourceState resources, DayContext context, string sourceId, ActionType? actionType = null)
        {
            EventResolution dynamicEvent = eventSystem.ResolveEvent(sourceId, resources, context, actionType);
            resourceSystem.Clamp(resources);
            familySystem.UpdateFamilyStates(resources);

            var report = new DayReport
            {
                Summary = string.IsNullOrWhiteSpace(dynamicEvent?.Summary)
                    ? $"{sourceId} 事件结算完成。"
                    : dynamicEvent.Summary,
                TriggeredEvent = dynamicEvent
            };

            AppendEventResolution(report, dynamicEvent);
            report.EventLogs.Add(familySystem.GetHighestPriorityAlert(resources));
            return report;
        }

        private static void AppendEventResolution(DayReport report, EventResolution resolution)
        {
            if (report == null || resolution == null)
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(resolution.EventName))
            {
                report.EventLogs.Add($"事件：{resolution.EventName}");
            }

            if (!string.IsNullOrWhiteSpace(resolution.Summary))
            {
                report.EventLogs.Add(resolution.Summary);
            }

            if (resolution.AppliedEffects != null)
            {
                foreach (string effect in resolution.AppliedEffects)
                {
                    if (!string.IsNullOrWhiteSpace(effect))
                    {
                        report.EventLogs.Add(effect);
                    }
                }
            }
        }
    }
}
