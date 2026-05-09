using System.Collections.Generic;
using JourneyToTheWest.Data;
using JourneyToTheWest.Systems;
using JourneyToTheWest.UI;
using UnityEngine;
using UnityEngine.UI;

namespace JourneyToTheWest.Core
{
    public class DayLoopManager : MonoBehaviour
    {
        public ResourceState Resources { get; private set; }
        public DayContext Context { get; private set; }
        public IReadOnlyList<FamilyMemberState> FamilyMembers => familySystem.Members;
        public DifficultyLevel CurrentDifficulty { get; private set; } = DifficultyLevel.Normal;
        public GameFlowState CurrentFlowState { get; private set; } = GameFlowState.MainMenu;

        [Header("SO 配置（可选，留空则从 Resources 自动加载）")]
        [Tooltip("资源配置列表，顺序：面粉/肉/蔬菜/健康/心情/耐力")]
        public ResourceConfig[] ResourceConfigs;

        [Tooltip("环境视觉配置")]
        public EnvironmentConfig EnvironmentConfig;

        [Tooltip("UI 主题配置")]
        public UIThemeConfig ThemeConfig;

        [Tooltip("物品配置列表")]
        public ItemConfig[] ItemConfigs;

        [Tooltip("事件配置列表")]
        public EventConfig[] EventConfigs;

        [Header("音频（可选）")]
        [Tooltip("留空时自动在当前对象上补 AudioManager")]
        public AudioManager AudioManager;

        [Header("场景接入")]
        [Tooltip("优先复用场景中现成的 Canvas；找不到时自动创建 PrototypeCanvas")]
        [SerializeField] private bool preferSceneCanvas = true;

        [Header("启动流程")]
        [Tooltip("启用后先显示主菜单，再进入正式游戏 UI")]
        [SerializeField] private bool startFromMainMenu = true;

        private ResourceSystem resourceSystem;
        private ActionSystem actionSystem;
        private EventSystem eventSystem;
        private InventorySystem inventorySystem;
        private FamilySystem familySystem;
        private EnvironmentSystem environmentSystem;
        private HUDController hudController;
        private InteriorViewController interiorController;
        private ExteriorViewController exteriorController;
        private CampDecisionPanel campDecisionPanel;
        private MainMenuController mainMenuController;

        private void Awake()
        {
            resourceSystem = new ResourceSystem();
            familySystem = new FamilySystem();
            eventSystem = new EventSystem();
            environmentSystem = new EnvironmentSystem();

            Resources = new ResourceState();
            Context = new DayContext();
            inventorySystem = new InventorySystem(Resources);
            actionSystem = new ActionSystem(resourceSystem, eventSystem, familySystem);

            LoadSOReferencesIfNeeded();
            eventSystem.SetConfigs(EventConfigs);
            ResolveAudioManager();
        }

        private void Start()
        {
            BuildPrototypeUI();

            if (startFromMainMenu)
            {
                OpenMainMenu();
            }
            else
            {
                StartNewGame(DifficultyLevel.Normal);
            }

            RefreshAudioState();
        }

        private void LoadSOReferencesIfNeeded()
        {
            if (EnvironmentConfig == null)
                EnvironmentConfig = UnityEngine.Resources.Load<EnvironmentConfig>("ScriptableObjects/Environment/DefaultEnvironment");

            if (ThemeConfig == null)
                ThemeConfig = UnityEngine.Resources.Load<UIThemeConfig>("ScriptableObjects/UI/DefaultTheme");

            if (ResourceConfigs == null || ResourceConfigs.Length == 0)
            {
                var configs = new List<ResourceConfig>();
                string[] names = { "Flour", "Meat", "Vegetables", "Health", "Mood", "Stamina" };
                foreach (var n in names)
                {
                    var rc = UnityEngine.Resources.Load<ResourceConfig>($"ScriptableObjects/Resources/{n}");
                    if (rc != null) configs.Add(rc);
                }
                ResourceConfigs = configs.ToArray();
            }

            if (ItemConfigs == null || ItemConfigs.Length == 0)
            {
                var loaded = UnityEngine.Resources.LoadAll<ItemConfig>("ScriptableObjects/Items");
                if (loaded != null && loaded.Length > 0)
                    ItemConfigs = loaded;
            }

            if (EventConfigs == null || EventConfigs.Length == 0)
            {
                var loaded = UnityEngine.Resources.LoadAll<EventConfig>("ScriptableObjects/Events");
                if (loaded != null && loaded.Length > 0)
                    EventConfigs = loaded;
            }
        }

        public void OpenMainMenu()
        {
            CurrentFlowState = GameFlowState.MainMenu;
            SetGameplayUIVisible(false);
            mainMenuController.ShowMenu(SaveSystem.HasSave());
            RefreshAudioState();
        }

        public void StartNewGame(DifficultyLevel difficulty)
        {
            CurrentDifficulty = difficulty;
            var setup = CreateNewGameSetup(difficulty);
            ApplyNewGameSetup(setup);
            Context.LastLog = $"你选择了{GetDifficultyLabel(difficulty)}难度，车队准备重新出发。";
            CurrentFlowState = GameFlowState.InGame;
            mainMenuController.HideMenu();
            BeginMorning();
            SaveCurrentGame();
            RefreshAudioState();
        }

        public void ContinueSavedGame()
        {
            var saveData = SaveSystem.Load();
            if (saveData == null)
            {
                OpenMainMenu();
                return;
            }

            CurrentDifficulty = saveData.Difficulty;
            Resources = CloneResources(saveData.Resources);
            Context = CloneContext(saveData.Context);
            familySystem.ResetMembers(saveData.FamilyMembers);
            inventorySystem = new InventorySystem(Resources);
            actionSystem = new ActionSystem(resourceSystem, eventSystem, familySystem);

            CurrentFlowState = GameFlowState.InGame;
            mainMenuController.HideMenu();
            SetGameplayUIVisible(true);
            RefreshAllViews();
            RefreshAudioState();
        }

        public void SaveCurrentGame()
        {
            if (CurrentFlowState != GameFlowState.InGame)
            {
                return;
            }

            var snapshot = SaveSystem.CreateSnapshot(CurrentDifficulty, Resources, Context, FamilyMembers);
            SaveSystem.Save(snapshot);
        }

        public void ExitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private NewGameSetup CreateNewGameSetup(DifficultyLevel difficulty)
        {
            switch (difficulty)
            {
                case DifficultyLevel.Easy:
                    return new NewGameSetup
                    {
                        Difficulty = DifficultyLevel.Easy,
                        StartingResources = new ResourceState
                        {
                            Flour = 16,
                            Meat = 9,
                            Vegetables = 8,
                            Health = 10,
                            Mood = 9,
                            Stamina = 9,
                            Favor = 70,
                            Fuel = 8,
                            Tools = 5,
                            Lumber = 6,
                            Medicine = 4,
                            Fatigue = 1,
                            DistanceToNextStop = 2,
                            DayCount = 1,
                            MonthLabel = "五月中旬"
                        },
                        StartingFamilyMembers = new List<FamilyMemberState>
                        {
                            new FamilyMemberState { Name = "阿春", StatusNote = "正在整理车内物资。" },
                            new FamilyMemberState { Name = "小满", StatusNote = "一路上总想看看车外。" },
                            new FamilyMemberState { Name = "陈叔", StatusNote = "关心牛车与道路情况。" },
                            new FamilyMemberState { Name = "阿禾", StatusNote = "帮忙照顾牲口与行李。" }
                        }
                    };
                case DifficultyLevel.Hard:
                    return new NewGameSetup
                    {
                        Difficulty = DifficultyLevel.Hard,
                        StartingResources = new ResourceState
                        {
                            Flour = 9,
                            Meat = 3,
                            Vegetables = 2,
                            Health = 8,
                            Mood = 6,
                            Stamina = 6,
                            Favor = 30,
                            Fuel = 3,
                            Tools = 1,
                            Lumber = 2,
                            Medicine = 1,
                            Fatigue = 3,
                            DistanceToNextStop = 3,
                            DayCount = 1,
                            MonthLabel = "五月中旬"
                        },
                        StartingFamilyMembers = new List<FamilyMemberState>
                        {
                            new FamilyMemberState { Name = "阿春", StatusNote = "正在整理车内物资。" },
                            new FamilyMemberState { Name = "陈叔", StatusNote = "关心牛车与道路情况。" }
                        }
                    };
                default:
                    return new NewGameSetup
                    {
                        Difficulty = DifficultyLevel.Normal,
                        StartingResources = new ResourceState
                        {
                            Flour = 12,
                            Meat = 6,
                            Vegetables = 5,
                            Health = 10,
                            Mood = 8,
                            Stamina = 8,
                            Favor = 50,
                            Fuel = 5,
                            Tools = 3,
                            Lumber = 4,
                            Medicine = 2,
                            Fatigue = 2,
                            DistanceToNextStop = 2,
                            DayCount = 1,
                            MonthLabel = "五月中旬"
                        },
                        StartingFamilyMembers = familySystem.CreateDefaultMembers()
                    };
            }
        }

        private void ApplyNewGameSetup(NewGameSetup setup)
        {
            Resources = CloneResources(setup.StartingResources);
            Context = new DayContext();
            familySystem.ResetMembers(setup.StartingFamilyMembers);
            familySystem.UpdateFamilyStates(Resources);
            inventorySystem = new InventorySystem(Resources);
            actionSystem = new ActionSystem(resourceSystem, eventSystem, familySystem);
            SetGameplayUIVisible(true);
        }

        public void BeginMorning()
        {
            environmentSystem.AdvanceDayEnvironment(Resources, Context);
            Context.CurrentPhase = DayPhase.Morning;
            Context.CurrentView = ViewMode.Exterior;
            Context.LastLog = $"第 {Resources.DayCount} 天开始，天气{GetWeatherLabel(Context.Weather)}，目标：{Context.RouteTarget}。";
            Context.CurrentAlert = familySystem.GetHighestPriorityAlert(Resources);
            Context.CurrentEventName = string.Empty;
            Context.CurrentEventSourceId = string.Empty;
            Context.CurrentEventSummary = string.Empty;
            RefreshAllViews();
            RefreshAudioState();
        }

        public void SwitchView(ViewMode viewMode)
        {
            if (CurrentFlowState != GameFlowState.InGame)
            {
                return;
            }

            Context.CurrentView = viewMode;
            RefreshAllViews();
            RefreshAudioState();
        }

        public void ContinueTravelToDusk()
        {
            if (CurrentFlowState != GameFlowState.InGame)
            {
                return;
            }

            Context.CurrentPhase = DayPhase.Daytime;
            DayReport report = actionSystem.ResolveTravel(Resources, Context);
            AppendReport(report);
            Context.CurrentPhase = DayPhase.Dusk;
            Context.CurrentView = ViewMode.Camp;
            Context.CurrentAlert = report.TriggeredEvent != null && !string.IsNullOrWhiteSpace(report.TriggeredEvent.Alert)
                ? report.TriggeredEvent.Alert
                : "黄昏将至，决定今晚如何扎营。";
            RefreshAllViews();
            SaveCurrentGame();
            PlayEventCue(report);
            RefreshAudioState();
        }

        public void ResolveCamp(ActionType actionType)
        {
            if (CurrentFlowState != GameFlowState.InGame)
            {
                return;
            }

            DayReport report = actionSystem.ResolveCamp(Resources, Context, actionType);
            AppendReport(report);
            Context.CurrentPhase = DayPhase.Night;
            PlayEventCue(report);
            EndOfDay();
            SaveCurrentGame();
            RefreshAudioState();
        }

        public void TriggerEventFromSource(string sourceId, ActionType? actionType = null)
        {
            if (CurrentFlowState != GameFlowState.InGame)
            {
                return;
            }

            DayReport report = actionSystem.ResolveDynamicEvent(Resources, Context, sourceId, actionType);
            AppendReport(report);
            RefreshAllViews();
            SaveCurrentGame();
            PlayEventCue(report);
            RefreshAudioState();
        }

        private void EndOfDay()
        {
            familySystem.UpdateFamilyStates(Resources);
            resourceSystem.Clamp(Resources);
            Resources.DayCount += 1;
            BeginMorning();
        }

        private void AppendReport(DayReport report)
        {
            if (report == null) return;
            Context.LastLog = report.Summary;

            if (report.TriggeredEvent != null)
            {
                Context.CurrentEventName = report.TriggeredEvent.EventName;
                Context.CurrentEventSourceId = report.TriggeredEvent.SourceId;
                Context.CurrentEventSummary = report.TriggeredEvent.Summary;

                if (!string.IsNullOrWhiteSpace(report.TriggeredEvent.Alert))
                {
                    Context.CurrentAlert = report.TriggeredEvent.Alert;
                }
            }
            else if (report.EventLogs.Count > 0)
            {
                Context.CurrentAlert = report.EventLogs[report.EventLogs.Count - 1];
            }
        }

        private void BuildPrototypeUI()
        {
            GameObject canvasRoot = ResolveCanvasRoot();
            EnsureCanvasComponents(canvasRoot);

            mainMenuController = GetOrAddController<MainMenuController>(canvasRoot);
            hudController = GetOrAddController<HUDController>(canvasRoot);
            interiorController = GetOrAddController<InteriorViewController>(canvasRoot);
            exteriorController = GetOrAddController<ExteriorViewController>(canvasRoot);
            campDecisionPanel = GetOrAddController<CampDecisionPanel>(canvasRoot);

            mainMenuController.Initialize(this);
            hudController.Initialize(this);
            interiorController.Initialize(this);
            exteriorController.Initialize(this);
            campDecisionPanel.Initialize(this);
        }

        private GameObject ResolveCanvasRoot()
        {
            if (preferSceneCanvas)
            {
                var existingCanvas = Object.FindObjectOfType<Canvas>();
                if (existingCanvas != null)
                {
                    return existingCanvas.gameObject;
                }
            }

            var canvasRoot = new GameObject("PrototypeCanvas");
            canvasRoot.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            return canvasRoot;
        }

        private void EnsureCanvasComponents(GameObject canvasRoot)
        {
            var canvas = canvasRoot.GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = canvasRoot.AddComponent<Canvas>();
            }
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            if (canvasRoot.GetComponent<CanvasScaler>() == null)
            {
                canvasRoot.AddComponent<CanvasScaler>();
            }

            if (canvasRoot.GetComponent<GraphicRaycaster>() == null)
            {
                canvasRoot.AddComponent<GraphicRaycaster>();
            }
        }

        private T GetOrAddController<T>(GameObject root) where T : Component
        {
            var controller = root.GetComponent<T>();
            if (controller == null)
            {
                controller = root.AddComponent<T>();
            }

            return controller;
        }

        private void ResolveAudioManager()
        {
            if (AudioManager == null)
            {
                AudioManager = GetComponent<AudioManager>();
            }

            if (AudioManager == null)
            {
                AudioManager = gameObject.AddComponent<AudioManager>();
            }
        }

        private void RefreshAudioState()
        {
            if (AudioManager == null)
            {
                return;
            }

            AudioManager.RefreshForState(CurrentFlowState, Context, Resources);
        }

        private void PlayEventCue(DayReport report)
        {
            if (AudioManager == null || report?.TriggeredEvent == null)
            {
                return;
            }

            AudioManager.PlayEventCue(report.TriggeredEvent);
        }

        public void RefreshAllViews()
        {
            if (CurrentFlowState != GameFlowState.InGame)
            {
                return;
            }

            hudController.Refresh();
            interiorController.Refresh();
            exteriorController.Refresh();
            campDecisionPanel.Refresh();
        }

        private void SetGameplayUIVisible(bool visible)
        {
            hudController.SetVisible(visible);
            interiorController.SetVisible(visible);
            exteriorController.SetVisible(visible);
            campDecisionPanel.SetVisible(visible);
        }

        private string GetDifficultyLabel(DifficultyLevel difficulty)
        {
            return difficulty switch
            {
                DifficultyLevel.Easy => "简单",
                DifficultyLevel.Hard => "困难",
                _ => "普通"
            };
        }

        private string GetWeatherLabel(WeatherType weather)
        {
            if (EnvironmentConfig != null)
            {
                var wv = EnvironmentConfig.FindWeather(weather);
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
    }
}
