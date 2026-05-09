using System.Collections.Generic;
using UnityEngine;

namespace JourneyToTheWest.Data
{
    /// <summary>
    /// 资源档位配置：每种资源（面粉/肉/蔬菜/健康/心情/耐力）对应一份 SO，
    /// 列出从"见底"到"充足"各档位的视觉映射。
    /// <para>使用方式：通过 CreateAssetMenu 创建，拖到 ResourceConfig.Tiers 字段引用即可。</para>
    /// </summary>
    [CreateAssetMenu(fileName = "ResourceTierConfig", menuName = "JourneyToTheWest/Resource Tier Config")]
    public class ResourceTierConfig : ScriptableObject
    {
        [Tooltip("对应的资源类型名称，纯标识用")]
        public string ResourceTypeName;

        [Tooltip("档位列表，建议按 MinAmount 从小到大排列")]
        public List<ResourceTierVisual> Tiers = new List<ResourceTierVisual>();

        /// <summary>
        /// 根据当前数量查找匹配的档位，找不到返回 null。
        /// </summary>
        public ResourceTierVisual FindTier(int amount)
        {
            for (int i = 0; i < Tiers.Count; i++)
            {
                var t = Tiers[i];
                if (amount >= t.MinAmount && amount <= t.MaxAmount)
                    return t;
            }
            return null;
        }

        /// <summary>
        /// 根据当前数量获取档位名称，找不到返回 "???"。
        /// </summary>
        public string GetTierName(int amount)
        {
            var tier = FindTier(amount);
            return tier != null ? tier.TierName : "???";
        }
    }
}
