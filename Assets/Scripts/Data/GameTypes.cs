using System;
using System.Collections.Generic;
using UnityEngine;

namespace JourneyToTheWest.Data
{
    public enum DayPhase
    {
        Morning,
        Daytime,
        Dusk,
        Night
    }

    public enum ActionType
    {
        ContinueTravel,
        ComfortableCamp,
        ModestCamp,
        SimpleCamp,
        RationCamp
    }

    public enum ViewMode
    {
        Interior,
        Exterior,
        Map,
        Camp
    }

    public enum TerrainType
    {
        Grassland,
        Forest,
        Mountain,
        Riverside,
        Arid
    }

    public enum WeatherType
    {
        Sunny,
        Windy,
        Rainy,
        Snowy,
        Overcast
    }

    public enum GameFlowState
    {
        MainMenu,
        InGame
    }

    public enum DifficultyLevel
    {
        Easy,
        Normal,
        Hard
    }

    public static class EventSourceIds
    {
        public const string Any = "any";
        public const string Travel = "travel";
        public const string Camp = "camp";
        public const string Interior = "interior";
    }

    [Serializable]
    public class ResourceState
    {
        public int Flour = 12;
        public int Meat = 6;
        public int Vegetables = 5;
        public int Health = 10;
        public int Mood = 8;
        public int Stamina = 8;
        public int Favor = 50;
        public int Fuel = 5;
        public int Tools = 3;
        public int Lumber = 4;
        public int Medicine = 2;
        public int Fatigue = 2;
        public int DistanceToNextStop = 2;
        public int DayCount = 1;
        public string MonthLabel = "五月中旬";
    }

    [Serializable]
    public class FamilyMemberState
    {
        public string Name;
        public int Health = 10;
        public int Mood = 8;
        public int Fatigue = 2;
        public bool HasEvent;
        public string StatusNote;
    }

    [Serializable]
    public class DayContext
    {
        public DayPhase CurrentPhase = DayPhase.Morning;
        public ViewMode CurrentView = ViewMode.Exterior;
        public TerrainType Terrain = TerrainType.Grassland;
        public WeatherType Weather = WeatherType.Sunny;
        public string RouteTarget = "前往下一个水源";
        public string LastLog = "车队准备继续向西。";
        public string CurrentAlert = "一切平稳。";
        public string CurrentEventName = string.Empty;
        public string CurrentEventSourceId = string.Empty;
        public string CurrentEventSummary = string.Empty;
    }

    [Serializable]
    public class EventResolution
    {
        public string SourceId;
        public string EventId;
        public string EventName;
        public string Description;
        public string Summary;
        public string Alert;
        public List<string> AppliedEffects = new List<string>();
    }

    [Serializable]
    public class DayReport
    {
        public string Summary;
        public EventResolution TriggeredEvent;
        public List<string> EventLogs = new List<string>();
    }

    [Serializable]
    public class NewGameSetup
    {
        public DifficultyLevel Difficulty = DifficultyLevel.Normal;
        public ResourceState StartingResources = new ResourceState();
        public List<FamilyMemberState> StartingFamilyMembers = new List<FamilyMemberState>();
    }

    [Serializable]
    public class SaveGameData
    {
        public DifficultyLevel Difficulty = DifficultyLevel.Normal;
        public ResourceState Resources = new ResourceState();
        public DayContext Context = new DayContext();
        public List<FamilyMemberState> FamilyMembers = new List<FamilyMemberState>();
        public string SavedAt;
    }

    public static class ResourceVisuals
    {
        public static string ToTierLabel(int amount)
        {
            if (amount <= 0) return "见底";
            if (amount <= 3) return "偏低";
            if (amount <= 7) return "中等";
            return "充足";
        }

        public static Color ToTierColor(int amount)
        {
            if (amount <= 0) return Color.red;
            if (amount <= 3) return new Color(1f, 0.5f, 0f);
            if (amount <= 7) return Color.yellow;
            return Color.green;
        }
    }
}
