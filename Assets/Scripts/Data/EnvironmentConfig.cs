using UnityEngine;

namespace JourneyToTheWest.Data
{
    // ─── 天气视觉 ───────────────────────────────────────

    [System.Serializable]
    public class WeatherVisual
    {
        public WeatherType Weather;
        public Sprite BackgroundSprite;
        public Sprite WeatherEffectSprite;
        public Color SkyColor = Color.cyan;
        public Color AmbientColor = Color.gray;
        [TextArea(1, 2)] public string FlavorText;
    }

    // ─── 地形视觉 ───────────────────────────────────────

    [System.Serializable]
    public class TerrainVisual
    {
        public TerrainType Terrain;
        public Sprite GroundSprite;
        public Sprite BackgroundSprite;
        public float TravelSpeedMultiplier = 1f;
        [TextArea(1, 2)] public string FlavorText;
    }

    // ─── 季节视觉 ───────────────────────────────────────

    [System.Serializable]
    public class SeasonVisual
    {
        public string SeasonName;
        public Color FoliageColor = Color.green;
        public Color LightColor = Color.white;
        public float DayLengthHours = 12f;
        [TextArea(1, 2)] public string FlavorText;
    }

    // ─── 环境总配置 SO ──────────────────────────────────

    /// <summary>
    /// 环境视觉总配置：包含天气、地形、季节三大维度的美术素材与参数。
    /// <para>每份 SO 代表一个"世界区域"或"章节"的环境风格，可按关卡切换。</para>
    /// </summary>
    [CreateAssetMenu(fileName = "EnvironmentConfig", menuName = "JourneyToTheWest/Environment Config")]
    public class EnvironmentConfig : ScriptableObject
    {
        [Header("天气")]
        public WeatherVisual[] WeatherVisuals;

        [Header("地形")]
        public TerrainVisual[] TerrainVisuals;

        [Header("季节")]
        public SeasonVisual[] SeasonVisuals;

        // ── 快速查找 ──────────────────────────────────────

        public WeatherVisual FindWeather(WeatherType w)
        {
            if (WeatherVisuals == null) return null;
            for (int i = 0; i < WeatherVisuals.Length; i++)
                if (WeatherVisuals[i].Weather == w) return WeatherVisuals[i];
            return null;
        }

        public TerrainVisual FindTerrain(TerrainType t)
        {
            if (TerrainVisuals == null) return null;
            for (int i = 0; i < TerrainVisuals.Length; i++)
                if (TerrainVisuals[i].Terrain == t) return TerrainVisuals[i];
            return null;
        }
    }
}
