using System.IO;
using JourneyToTheWest.Data;
using UnityEditor;
using UnityEngine;

namespace JourneyToTheWest.Editor
{
    public static class DefaultSOGenerator
    {
        private const string Root = "Assets/Resources/ScriptableObjects";

        [MenuItem("JourneyToTheWest/Generate Default ScriptableObjects")]
        public static void GenerateAll()
        {
            EnsureFolder(Root);
            EnsureFolder($"{Root}/Resources");
            EnsureFolder($"{Root}/Environment");
            EnsureFolder($"{Root}/UI");
            EnsureFolder($"{Root}/Events");
            EnsureFolder($"{Root}/Items");

            GenerateResourceConfigs();
            GenerateEnvironmentConfig();
            GenerateUIThemeConfig();
            GenerateEventConfigs();
            GenerateItemConfigs();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            string name = Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
                EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }

        private static void EnsureParentFolder(string assetPath)
        {
            string dir = Path.GetDirectoryName(assetPath)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(dir))
                EnsureFolder(dir);
        }

        private static void GenerateResourceConfigs()
        {
            CreateResourceConfig("Flour", "面粉", new Color(0.92f, 0.88f, 0.74f));
            CreateResourceConfig("Meat", "肉", new Color(0.75f, 0.36f, 0.32f));
            CreateResourceConfig("Vegetables", "蔬菜", new Color(0.43f, 0.72f, 0.41f));
            CreateResourceConfig("Health", "健康", new Color(0.76f, 0.28f, 0.32f));
            CreateResourceConfig("Mood", "心情", new Color(0.96f, 0.72f, 0.35f));
            CreateResourceConfig("Stamina", "耐力", new Color(0.42f, 0.63f, 0.92f));
        }

        private static void CreateResourceConfig(string fileName, string resourceName, Color accent)
        {
            string path = $"{Root}/Resources/{fileName}.asset";
            if (AssetDatabase.LoadAssetAtPath<ResourceConfig>(path) != null) return;

            var config = ScriptableObject.CreateInstance<ResourceConfig>();
            config.ResourceName = resourceName;
            config.InteriorAccentColor = accent;
            AssetDatabase.CreateAsset(config, path);
        }

        private static void GenerateEnvironmentConfig()
        {
            string path = $"{Root}/Environment/DefaultEnvironment.asset";
            if (AssetDatabase.LoadAssetAtPath<EnvironmentConfig>(path) != null) return;

            var config = ScriptableObject.CreateInstance<EnvironmentConfig>();
            config.WeatherVisuals = new[]
            {
                new WeatherVisual { Weather = WeatherType.Sunny, FlavorText = "晴", SkyColor = new Color(0.55f, 0.82f, 1f), AmbientColor = Color.white },
                new WeatherVisual { Weather = WeatherType.Windy, FlavorText = "起风", SkyColor = new Color(0.72f, 0.82f, 0.92f), AmbientColor = new Color(0.9f, 0.9f, 0.95f) },
                new WeatherVisual { Weather = WeatherType.Rainy, FlavorText = "下雨", SkyColor = new Color(0.35f, 0.42f, 0.52f), AmbientColor = new Color(0.72f, 0.76f, 0.82f) },
                new WeatherVisual { Weather = WeatherType.Snowy, FlavorText = "落雪", SkyColor = new Color(0.85f, 0.9f, 0.96f), AmbientColor = new Color(0.94f, 0.97f, 1f) },
                new WeatherVisual { Weather = WeatherType.Overcast, FlavorText = "阴天", SkyColor = new Color(0.62f, 0.66f, 0.7f), AmbientColor = new Color(0.82f, 0.84f, 0.86f) }
            };
            config.TerrainVisuals = new[]
            {
                new TerrainVisual { Terrain = TerrainType.Grassland, TravelSpeedMultiplier = 1f, FlavorText = "草色绵延，路况尚可。" },
                new TerrainVisual { Terrain = TerrainType.Forest, TravelSpeedMultiplier = 0.9f, FlavorText = "林木渐密，行路需更谨慎。" },
                new TerrainVisual { Terrain = TerrainType.Mountain, TravelSpeedMultiplier = 0.75f, FlavorText = "山路陡峭，车马都要更费力。" },
                new TerrainVisual { Terrain = TerrainType.Riverside, TravelSpeedMultiplier = 1.05f, FlavorText = "傍水而行，补给略方便一些。" },
                new TerrainVisual { Terrain = TerrainType.Arid, TravelSpeedMultiplier = 0.85f, FlavorText = "地面干裂，风沙不断消耗体力。" }
            };
            config.SeasonVisuals = new[]
            {
                new SeasonVisual { SeasonName = "春", FoliageColor = new Color(0.58f, 0.82f, 0.46f), LightColor = new Color(1f, 0.97f, 0.9f), DayLengthHours = 12f, FlavorText = "风还带寒意，但万物已在回暖。" },
                new SeasonVisual { SeasonName = "夏", FoliageColor = new Color(0.32f, 0.72f, 0.28f), LightColor = new Color(1f, 0.98f, 0.82f), DayLengthHours = 14f, FlavorText = "日照渐长，白昼行程更充裕。" },
                new SeasonVisual { SeasonName = "秋", FoliageColor = new Color(0.82f, 0.62f, 0.28f), LightColor = new Color(1f, 0.92f, 0.78f), DayLengthHours = 11f, FlavorText = "天高风紧，行旅也更显苍凉。" },
                new SeasonVisual { SeasonName = "冬", FoliageColor = new Color(0.75f, 0.78f, 0.82f), LightColor = new Color(0.88f, 0.9f, 0.96f), DayLengthHours = 9f, FlavorText = "寒气压得很低，夜里需更早扎营。" }
            };
            AssetDatabase.CreateAsset(config, path);
        }

        private static void GenerateUIThemeConfig()
        {
            string path = $"{Root}/UI/DefaultTheme.asset";
            if (AssetDatabase.LoadAssetAtPath<UIThemeConfig>(path) != null) return;

            var config = ScriptableObject.CreateInstance<UIThemeConfig>();
            config.NeutralColor = new Color(0.88f, 0.85f, 0.78f);
            config.ViewThemes = new[]
            {
                new ViewTheme
                {
                    ViewMode = ViewMode.Interior,
                    PrimaryColor = new Color(0.96f, 0.85f, 0.65f),
                    SecondaryColor = new Color(0.52f, 0.34f, 0.22f),
                    PanelBgColor = new Color(0.2f, 0.12f, 0.08f, 0.86f)
                },
                new ViewTheme
                {
                    ViewMode = ViewMode.Exterior,
                    PrimaryColor = new Color(0.75f, 0.9f, 0.82f),
                    SecondaryColor = new Color(0.28f, 0.44f, 0.36f),
                    PanelBgColor = new Color(0.08f, 0.15f, 0.11f, 0.84f)
                },
                new ViewTheme
                {
                    ViewMode = ViewMode.Map,
                    PrimaryColor = new Color(0.7f, 0.65f, 0.5f),
                    SecondaryColor = new Color(0.5f, 0.45f, 0.35f),
                    PanelBgColor = new Color(0.1f, 0.1f, 0.08f, 0.8f)
                },
                new ViewTheme
                {
                    ViewMode = ViewMode.Camp,
                    PrimaryColor = new Color(0.9f, 0.7f, 0.4f),
                    SecondaryColor = new Color(0.6f, 0.4f, 0.2f),
                    PanelBgColor = new Color(0.08f, 0.05f, 0.02f, 0.8f)
                }
            };
            AssetDatabase.CreateAsset(config, path);
        }

        private static void GenerateEventConfigs()
        {
            CreateEventConfig(
                "StormEvent",
                "event.travel.storm",
                "暴风骤雨",
                EventSourceIds.Travel,
                20,
                2,
                description: "天空突然暗了下来，大颗雨点砸在车顶上。",
                result: "食物被淋湿，但大家挤在一起取暖，心情反而温暖了些。",
                alert: "暴雨压住了行程，物资受了点潮。",
                resEffect: "蔬菜 -1",
                moodEffect: "心情 +1",
                terrain: TerrainType.Grassland,
                limitTerrain: true,
                weather: WeatherType.Rainy,
                limitWeather: true,
                vegetablesDelta: -1,
                moodDelta: 1,
                fatigueDelta: 1);

            CreateEventConfig(
                "BanditEncounter",
                "event.travel.bandit",
                "路遇劫匪",
                EventSourceIds.Travel,
                30,
                1,
                description: "前方尘土飞扬，几个持刀的汉子拦住了去路。",
                result: "交出部分物资后对方放行，但也算破财消灾。",
                alert: "前路遭了匪，损失了一些口粮。",
                resEffect: "面粉 -2, 肉 -1",
                moodEffect: "心情 -2，人情 -1",
                terrain: TerrainType.Arid,
                limitTerrain: true,
                weather: WeatherType.Sunny,
                limitWeather: true,
                flourDelta: -2,
                meatDelta: -1,
                moodDelta: -2,
                favorDelta: -1);

            CreateEventConfig(
                "RiversideRest",
                "event.travel.riverside-rest",
                "河边歇脚",
                EventSourceIds.Travel,
                15,
                3,
                description: "清澈的河水就在路边，大家决定停下来洗漱和补给。",
                result: "在河边休息让人神清气爽，还抓到了几条鱼。",
                alert: "沿河补给顺利，队伍状态好转。",
                resEffect: "肉 +2，耐力 +1",
                moodEffect: "心情 +2",
                terrain: TerrainType.Riverside,
                limitTerrain: true,
                meatDelta: 2,
                staminaDelta: 1,
                moodDelta: 2);

            CreateEventConfig(
                "InteriorWhisper",
                "event.interior.whisper",
                "车内低语",
                EventSourceIds.Interior,
                10,
                2,
                description: "晨光刚透进车帘，家人正低声商量今天的安排。",
                result: "这点安稳的交流让大家心气稳了些。",
                alert: "车内气氛尚稳，大家愿意继续配合。",
                resEffect: "无直接物资变化",
                moodEffect: "心情 +1，人情 +1",
                phase: DayPhase.Morning,
                limitPhase: true,
                view: ViewMode.Interior,
                limitView: true,
                moodDelta: 1,
                favorDelta: 1);

            CreateEventConfig(
                "ThinFirelight",
                "event.camp.thin-firelight",
                "火光单薄",
                EventSourceIds.Camp,
                20,
                2,
                description: "营火勉强维持着亮度，大家围坐时都下意识往火边靠了靠。",
                result: "虽然撑过了夜色，但疲惫并没有彻底散掉。",
                alert: "火势偏弱，今晚恢复有限。",
                resEffect: "燃料 -1",
                moodEffect: "疲劳 +1",
                phase: DayPhase.Dusk,
                limitPhase: true,
                fuelDelta: -1,
                fatigueDelta: 1);
        }

        private static void CreateEventConfig(
            string fileName,
            string eventId,
            string eventName,
            string sourceIds,
            int priority,
            int weight,
            string description,
            string result,
            string alert,
            string resEffect,
            string moodEffect,
            TerrainType terrain = TerrainType.Grassland,
            bool limitTerrain = false,
            WeatherType weather = WeatherType.Sunny,
            bool limitWeather = false,
            DayPhase phase = DayPhase.Daytime,
            bool limitPhase = false,
            ViewMode view = ViewMode.Exterior,
            bool limitView = false,
            ActionType action = ActionType.ContinueTravel,
            bool limitAction = false,
            int flourDelta = 0,
            int meatDelta = 0,
            int vegetablesDelta = 0,
            int healthDelta = 0,
            int moodDelta = 0,
            int staminaDelta = 0,
            int favorDelta = 0,
            int fuelDelta = 0,
            int toolsDelta = 0,
            int lumberDelta = 0,
            int medicineDelta = 0,
            int fatigueDelta = 0)
        {
            string path = $"{Root}/Events/{fileName}.asset";
            EnsureParentFolder(path);
            if (AssetDatabase.LoadAssetAtPath<EventConfig>(path) != null) return;

            var config = ScriptableObject.CreateInstance<EventConfig>();
            config.EventId = eventId;
            config.EventName = eventName;
            config.TriggerSourceIds = sourceIds;
            config.Priority = priority;
            config.Weight = weight;
            config.LimitByTerrain = limitTerrain;
            config.RequiredTerrain = terrain;
            config.LimitByWeather = limitWeather;
            config.RequiredWeather = weather;
            config.LimitByPhase = limitPhase;
            config.RequiredPhase = phase;
            config.LimitByView = limitView;
            config.RequiredView = view;
            config.LimitByAction = limitAction;
            config.RequiredAction = action;
            config.Description = description;
            config.ResultSummary = result;
            config.AlertText = alert;
            config.ResourceEffectNote = resEffect;
            config.MoodEffectNote = moodEffect;
            config.FlourDelta = flourDelta;
            config.MeatDelta = meatDelta;
            config.VegetablesDelta = vegetablesDelta;
            config.HealthDelta = healthDelta;
            config.MoodDelta = moodDelta;
            config.StaminaDelta = staminaDelta;
            config.FavorDelta = favorDelta;
            config.FuelDelta = fuelDelta;
            config.ToolsDelta = toolsDelta;
            config.LumberDelta = lumberDelta;
            config.MedicineDelta = medicineDelta;
            config.FatigueDelta = fatigueDelta;
            AssetDatabase.CreateAsset(config, path);
        }

        private static void GenerateItemConfigs()
        {
            CreateItemConfig("HerbalMedicine", "草药包", false,
                "恢复少量健康值。",
                "Health", 2);

            CreateItemConfig("TeaSet", "茶具", true,
                "一套精致的茶具。泡上一壶好茶，家人的心情都会好起来。",
                "Mood", 2);

            CreateItemConfig("CartWheel", "备用车轮", false,
                "换上新车轮后行进速度恢复。",
                "Stamina", 2);
        }

        private static void CreateItemConfig(string fileName, string itemName,
            bool isLuxury, string effectDesc, string restoreRes, int restoreAmt)
        {
            string path = $"{Root}/Items/{fileName}.asset";
            EnsureParentFolder(path);
            if (AssetDatabase.LoadAssetAtPath<ItemConfig>(path) != null) return;

            var config = ScriptableObject.CreateInstance<ItemConfig>();
            config.ItemName = itemName;
            config.IsLuxury = isLuxury;
            config.EffectDescription = effectDesc;
            config.RestoreResourceName = restoreRes;
            config.RestoreAmount = restoreAmt;
            AssetDatabase.CreateAsset(config, path);
        }
    }
}
