using JourneyToTheWest.Data;
using UnityEngine;

namespace JourneyToTheWest.Systems
{
    public class ResourceSystem
    {
        public void ConsumeTravelCost(ResourceState state, TerrainType terrain, WeatherType weather)
        {
            int flourCost = 1;
            int staminaCost = 1;
            int fatigueGain = 1;
            int fuelGain = 0;
            int favorDelta = 0;

            switch (terrain)
            {
                case TerrainType.Forest:
                    fuelGain += 1;
                    break;
                case TerrainType.Mountain:
                    staminaCost += 2;
                    fatigueGain += 2;
                    break;
                case TerrainType.Riverside:
                    favorDelta += 1;
                    break;
                case TerrainType.Arid:
                    flourCost += 1;
                    staminaCost += 1;
                    fatigueGain += 2;
                    fuelGain -= 1;
                    break;
            }

            switch (weather)
            {
                case WeatherType.Windy:
                    fatigueGain += 1;
                    break;
                case WeatherType.Rainy:
                    staminaCost += 1;
                    fuelGain -= 1;
                    break;
                case WeatherType.Snowy:
                    flourCost += 1;
                    staminaCost += 1;
                    fatigueGain += 1;
                    fuelGain -= 1;
                    break;
                case WeatherType.Overcast:
                    favorDelta -= 1;
                    break;
            }

            state.Flour -= flourCost;
            state.Stamina -= staminaCost;
            state.Fatigue += fatigueGain;
            state.Fuel += fuelGain;
            state.Favor += favorDelta;

            if (state.Flour < 0)
            {
                state.Health += state.Flour;
                state.Flour = 0;
            }
        }

        public void ApplyCampAction(ResourceState state, ActionType actionType)
        {
            switch (actionType)
            {
                case ActionType.ComfortableCamp:
                    state.Flour -= 1;
                    state.Meat -= 1;
                    state.Vegetables -= 1;
                    state.Fuel -= 2;
                    state.Mood += 2;
                    state.Health += 1;
                    state.Stamina += 2;
                    state.Fatigue -= 3;
                    state.Favor += 2;
                    break;
                case ActionType.ModestCamp:
                    state.Flour -= 1;
                    state.Fuel -= 1;
                    if (state.Meat > 0)
                    {
                        state.Meat -= 1;
                    }
                    else if (state.Vegetables > 0)
                    {
                        state.Vegetables -= 1;
                    }
                    state.Mood += 1;
                    state.Stamina += 1;
                    state.Fatigue -= 2;
                    break;
                case ActionType.SimpleCamp:
                    state.Flour -= 1;
                    state.Fuel -= 1;
                    state.Mood -= 1;
                    state.Stamina += 1;
                    state.Fatigue -= 1;
                    break;
                case ActionType.RationCamp:
                    state.Mood -= 2;
                    state.Health -= 1;
                    state.Fatigue += 1;
                    state.Favor -= 2;
                    break;
            }

            if (state.Fuel < 0)
            {
                state.Mood += state.Fuel;
                state.Fuel = 0;
            }
        }

        public void ApplyTravelFindings(ResourceState state, TerrainType terrain, WeatherType weather)
        {
            switch (terrain)
            {
                case TerrainType.Forest:
                    state.Lumber += 1;
                    break;
                case TerrainType.Riverside:
                    state.Vegetables += 1;
                    state.Favor += 1;
                    break;
                case TerrainType.Grassland:
                    state.Fuel += 1;
                    break;
            }

            if (weather == WeatherType.Sunny)
            {
                state.Mood += 1;
            }
        }

        public void Clamp(ResourceState state)
        {
            state.Flour = Mathf.Max(0, state.Flour);
            state.Meat = Mathf.Max(0, state.Meat);
            state.Vegetables = Mathf.Max(0, state.Vegetables);
            state.Health = Mathf.Clamp(state.Health, 0, 10);
            state.Mood = Mathf.Clamp(state.Mood, 0, 10);
            state.Stamina = Mathf.Clamp(state.Stamina, 0, 10);
            state.Favor = Mathf.Clamp(state.Favor, 0, 100);
            state.Fuel = Mathf.Max(0, state.Fuel);
            state.Tools = Mathf.Max(0, state.Tools);
            state.Lumber = Mathf.Max(0, state.Lumber);
            state.Medicine = Mathf.Max(0, state.Medicine);
            state.Fatigue = Mathf.Clamp(state.Fatigue, 0, 10);
            state.DistanceToNextStop = Mathf.Max(0, state.DistanceToNextStop);
        }
    }
}
