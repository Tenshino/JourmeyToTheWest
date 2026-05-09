using JourneyToTheWest.Data;

namespace JourneyToTheWest.Systems
{
    public class EnvironmentSystem
    {
        private readonly TerrainType[] terrainCycle =
        {
            TerrainType.Grassland,
            TerrainType.Riverside,
            TerrainType.Forest,
            TerrainType.Mountain,
            TerrainType.Arid
        };

        private readonly WeatherType[] weatherCycle =
        {
            WeatherType.Sunny,
            WeatherType.Windy,
            WeatherType.Overcast,
            WeatherType.Rainy,
            WeatherType.Sunny,
            WeatherType.Windy
        };

        public void AdvanceDayEnvironment(ResourceState resources, DayContext context)
        {
            int dayIndex = resources.DayCount % terrainCycle.Length;
            int weatherIndex = resources.DayCount % weatherCycle.Length;
            context.Terrain = terrainCycle[dayIndex];
            context.Weather = weatherCycle[weatherIndex];
            context.RouteTarget = context.Terrain switch
            {
                TerrainType.Riverside => "前往下一个渡口",
                TerrainType.Forest => "穿过前方林地",
                TerrainType.Mountain => "翻越下一段山道",
                TerrainType.Arid => "赶到下一个补水点",
                _ => "前往下一个水源"
            };
        }
    }
}
