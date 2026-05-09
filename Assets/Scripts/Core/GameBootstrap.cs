using UnityEngine;

namespace JourneyToTheWest.Core
{
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        public static void EnsurePrototypeRoot()
        {
            if (Object.FindObjectOfType<DayLoopManager>() != null)
            {
                return;
            }

            var root = new GameObject("GamePrototypeRoot");
            root.AddComponent<DayLoopManager>();
        }
    }
}
