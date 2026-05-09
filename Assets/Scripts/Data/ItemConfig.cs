using UnityEngine;

namespace JourneyToTheWest.Data
{
    /// <summary>
    /// 物品配置：每件可拾取 / 可使用的物品对应一份 SO。
    /// <para>美术素材入口：</para>
    /// <para>• Icon — 物品图标（物品栏 / 事件奖励弹窗）。</para>
    /// <para>• InteriorPropSprite — 车内视角下该物品的可视化道具 Sprite（如：奢侈品摆件）。</para>
    /// <para>• WorldPickupSprite — 车外/地图视角下该物品的拾取点图标。</para>
    /// </summary>
    [CreateAssetMenu(fileName = "ItemConfig", menuName = "JourneyToTheWest/Item Config")]
    public class ItemConfig : ScriptableObject
    {
        [Header("基本信息")]
        public string ItemName;

        [Tooltip("物品是否属于奢侈品（影响车内奢侈品角落展示）")]

        public bool IsLuxury;

        [Header("美术素材")]
        [Tooltip("物品图标（物品栏 / 事件奖励弹窗通用）")]
        public Sprite Icon;

        [Tooltip("车内视角下该物品的可视化道具 Sprite")]
        public Sprite InteriorPropSprite;

        [Tooltip("车外/地图视角下该物品的拾取点图标")]
        public Sprite WorldPickupSprite;

        [Header("效果")]
        [TextArea] public string EffectDescription;

        [Tooltip("使用后恢复的资源类型；空则不直接恢复资源")]
        public string RestoreResourceName;

        [Tooltip("使用后恢复的数量")]
        public int RestoreAmount;
    }
}
