using UnityEngine;

namespace JourneyToTheWest.Data
{
    /// <summary>
    /// 单个档位的视觉映射：当资源数量落在 [Min, Max] 区间时使用此档位的美术表现。
    /// 配置在 ResourceTierConfig 的列表中，按优先级从低到高排列。
    /// </summary>
    [System.Serializable]
    public class ResourceTierVisual
    {
        [Tooltip("档位名称，如：见底 / 偏低 / 中等 / 充足")]
        public string TierName;

        [Tooltip("档位生效的最低值（含）")]
        public int MinAmount;

        [Tooltip("档位生效的最高值（含）")]
        public int MaxAmount;

        [Tooltip("该档位在车内资源栏使用的图标")]
        public Sprite TierSprite;

        [Tooltip("该档位的强调色，用于进度条 / 数值文本变色")]
        public Color TierColor = Color.white;

        [Tooltip("车内该档位的简短描述")]
        [TextArea(1, 2)]
        public string TierDescription;
    }
}
