using System;
using System.Collections.Generic;
using JourneyToTheWest.Data;
using UnityEngine;

namespace JourneyToTheWest.Core
{
    public static class SaveSystem
    {
        private const string SaveSlotKey = "JourneyToTheWest.SaveSlot.001";

        public static bool HasSave()
        {
            return PlayerPrefs.HasKey(SaveSlotKey);
        }

        public static void Save(SaveGameData data)
        {
            if (data == null)
            {
                return;
            }

            data.SavedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string json = JsonUtility.ToJson(data);
            PlayerPrefs.SetString(SaveSlotKey, json);
            PlayerPrefs.Save();
        }

        public static SaveGameData Load()
        {
            if (!HasSave())
            {
                return null;
            }

            string json = PlayerPrefs.GetString(SaveSlotKey, string.Empty);
            if (string.IsNullOrEmpty(json))
            {
                return null;
            }

            return JsonUtility.FromJson<SaveGameData>(json);
        }

        public static void DeleteSave()
        {
            if (!HasSave())
            {
                return;
            }

            PlayerPrefs.DeleteKey(SaveSlotKey);
            PlayerPrefs.Save();
        }

        public static SaveGameData CreateSnapshot(DifficultyLevel difficulty, ResourceState resources, DayContext context, IReadOnlyList<FamilyMemberState> familyMembers)
        {
            var snapshot = new SaveGameData
            {
                Difficulty = difficulty,
                Resources = CloneResources(resources),
                Context = CloneContext(context)
            };

            if (familyMembers != null)
            {
                foreach (var member in familyMembers)
                {
                    if (member == null)
                    {
                        continue;
                    }

                    snapshot.FamilyMembers.Add(CloneMember(member));
                }
            }

            return snapshot;
        }

        private static ResourceState CloneResources(ResourceState source)
        {
            if (source == null)
            {
                return new ResourceState();
            }

            return new ResourceState
            {
                Flour = source.Flour,
                Meat = source.Meat,
                Vegetables = source.Vegetables,
                Health = source.Health,
                Mood = source.Mood,
                Stamina = source.Stamina,
                Favor = source.Favor,
                Fuel = source.Fuel,
                Tools = source.Tools,
                Lumber = source.Lumber,
                Medicine = source.Medicine,
                Fatigue = source.Fatigue,
                DistanceToNextStop = source.DistanceToNextStop,
                DayCount = source.DayCount,
                MonthLabel = source.MonthLabel
            };
        }

        private static DayContext CloneContext(DayContext source)
        {
            if (source == null)
            {
                return new DayContext();
            }

            return new DayContext
            {
                CurrentPhase = source.CurrentPhase,
                CurrentView = source.CurrentView,
                Terrain = source.Terrain,
                Weather = source.Weather,
                RouteTarget = source.RouteTarget,
                LastLog = source.LastLog,
                CurrentAlert = source.CurrentAlert,
                CurrentEventName = source.CurrentEventName,
                CurrentEventSourceId = source.CurrentEventSourceId,
                CurrentEventSummary = source.CurrentEventSummary
            };
        }

        private static FamilyMemberState CloneMember(FamilyMemberState member)
        {
            return new FamilyMemberState
            {
                Name = member.Name,
                Health = member.Health,
                Mood = member.Mood,
                Fatigue = member.Fatigue,
                HasEvent = member.HasEvent,
                StatusNote = member.StatusNote
            };
        }
    }
}
