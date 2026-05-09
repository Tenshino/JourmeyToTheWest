using UnityEngine;

namespace JourneyToTheWest.Data
{
    /// <summary>
    /// 事件配置：每个可触发的随机/条件事件对应一份 SO。
    /// 支持通过字符串来源池扩展，例如：travel、camp、interior、story-node、market。
    /// <para>美术素材入口：</para>
    /// <para>• EventIllustration — 事件弹窗的插图（半屏大图）。</para>
    /// <para>• OptionIcon — 选项按钮旁的小图标。</para>
    /// <para>• BackgroundOverride — 事件期间覆盖车外背景的 Sprite。</para>
    /// </summary>
    [CreateAssetMenu(fileName = "EventConfig", menuName = "JourneyToTheWest/Event Config")]
    public class EventConfig : ScriptableObject
    {
        [Header("基本信息")]
        public string EventId = "event.sample";
        public string EventName;

        [Tooltip("事件来源池 ID，可填写多个并用逗号分隔，例如：travel,camp；any 表示任意来源")]
        public string TriggerSourceIds = EventSourceIds.Travel;

        [Tooltip("优先级越高越先参与抽取，同优先级内再按权重随机")]
        public int Priority = 0;

        [Min(1)]
        public int Weight = 1;

        [Header("触发条件")]
        public bool LimitByTerrain;
        public TerrainType RequiredTerrain;

        public bool LimitByWeather;
        public WeatherType RequiredWeather;

        public bool LimitByPhase;
        public DayPhase RequiredPhase;

        public bool LimitByView;
        public ViewMode RequiredView;

        public bool LimitByAction;
        public ActionType RequiredAction;

        [Tooltip("-1 表示不限制")]
        public int MinFavor = -1;
        public int MaxFavor = -1;
        public int MinMood = -1;
        public int MaxMood = -1;
        public int MinHealth = -1;
        public int MaxHealth = -1;
        public int MinStamina = -1;
        public int MaxStamina = -1;
        public int MinFatigue = -1;
        public int MaxFatigue = -1;
        public int MinFuel = -1;
        public int MaxFuel = -1;

        [Header("美术素材")]
        [Tooltip("事件弹窗的半屏插图")]
        public Sprite EventIllustration;

        [Tooltip("选项按钮旁的小图标")]
        public Sprite OptionIcon;

        [Tooltip("事件期间覆盖车外背景的 Sprite")]
        public Sprite BackgroundOverride;

        [Header("文本")]
        [TextArea(2, 4)] public string Description;
        [TextArea(2, 4)] public string ResultSummary;
        [TextArea(1, 3)] public string AlertText;

        [Header("效果说明（用于 HUD / 日志）")]
        [TextArea] public string ResourceEffectNote;
        [TextArea] public string MoodEffectNote;

        [Header("数值效果")]
        public int FlourDelta;
        public int MeatDelta;
        public int VegetablesDelta;
        public int HealthDelta;
        public int MoodDelta;
        public int StaminaDelta;
        public int FavorDelta;
        public int FuelDelta;
        public int ToolsDelta;
        public int LumberDelta;
        public int MedicineDelta;
        public int FatigueDelta;
    }
}
