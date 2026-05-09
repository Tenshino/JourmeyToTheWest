using UnityEngine;

namespace JourneyToTheWest.Data
{
    /// <summary>
    /// 资源配置：每种可消耗资源（面粉/肉/蔬菜等）对应一份 SO。
    /// <para>美术素材入口：</para>
    /// <para>• TierConfig — 档位视觉映射（图标/颜色/描述），替代硬编码的 ToTierLabel。</para>
    /// <para>• Icon — 资源在 HUD 和物品栏中使用的统一小图标。</para>
    /// <para>• InteriorPropSprite — 车内视角下该资源的可视化道具 Sprite。</para>
    /// </summary>
    [CreateAssetMenu(fileName = "ResourceConfig", menuName = "JourneyToTheWest/Resource Config")]
    public class ResourceConfig : ScriptableObject
    {
        [Header("基本信息")]
        [Tooltip("资源名称")]
        public string ResourceName;

        [Tooltip("资源在 HUD / 物品栏中的统一图标")]
        public Sprite Icon;

        [Header("档位视觉")]
        [Tooltip("档位视觉映射配置，引用 ResourceTierConfig SO")]
        public ResourceTierConfig TierConfig;

        [Header("车内视觉")]
        [Tooltip("车内视角下该资源的可视化道具 Sprite（如：面粉袋/肉干架/菜篮）")]
        public Sprite InteriorPropSprite;

        [Tooltip("车内资源道具的强调色")]
        public Color InteriorAccentColor = Color.white;

        [Header("描述")]
        [TextArea] public string Description;

        // ── 便捷方法 ─────────────────────────────────────

        /// <summary>
        /// 获取档位名称；如果 TierConfig 未配置则回退到硬编码逻辑。
        /// </summary>
        public string GetTierLabel(int amount)
        {
            if (TierConfig != null)
                return TierConfig.GetTierName(amount);
            return ResourceVisuals.ToTierLabel(amount);
        }
    }
}
