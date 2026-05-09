using UnityEngine;
using UnityEngine.UI;

namespace JourneyToTheWest.Data
{
    // ─── 视角主题 ───────────────────────────────────────

    [System.Serializable]
    public class ViewTheme
    {
        [Tooltip("视角类型")]
        public ViewMode ViewMode;

        [Tooltip("该视角的背景图")]
        public Sprite BackgroundSprite;

        [Tooltip("该视角的主色调")]
        public Color PrimaryColor = Color.white;

        [Tooltip("该视角的次色调")]
        public Color SecondaryColor = Color.gray;

        [Tooltip("面板背景色（半透明遮罩）")]
        public Color PanelBgColor = new Color(0, 0, 0, 0.6f);

        [Tooltip("标题字体大小")]
        public int TitleFontSize = 24;

        [Tooltip("正文字体大小")]
        public int BodyFontSize = 16;
    }

    // ─── UI 主题总配置 SO ──────────────────────────────

    /// <summary>
    /// UI 主题配置：车内暖色调、车外冷色调、地图俯视、扎营暗色调等
    /// 各视角的视觉风格统一由这份 SO 控制。
    /// <para>支持运行时热切换主题（比如"怀旧纸色" vs "水墨风"）。</para>
    /// </summary>
    [CreateAssetMenu(fileName = "UIThemeConfig", menuName = "JourneyToTheWest/UI Theme Config")]
    public class UIThemeConfig : ScriptableObject
    {
        [Tooltip("主题名称，如：默认 / 水墨 / 怀旧")]
        public string ThemeName = "默认";

        [Tooltip("全局字体")]
        public Font GlobalFont;

        [Tooltip("各视角的主题配置")]
        public ViewTheme[] ViewThemes;

        [Header("通用资源")]
        [Tooltip("主按钮背景")]
        public Sprite ButtonBgSprite;
        [Tooltip("面板边框")]
        public Sprite PanelBorderSprite;
        [Tooltip("分割线")]
        public Sprite DividerSprite;
        [Tooltip("警告/危险色")]
        public Color DangerColor = Color.red;
        [Tooltip("安全/正常色")]
        public Color SafeColor = Color.green;
        [Tooltip("中立/提示色")]
        public Color NeutralColor = Color.yellow;

        // ── 快速查找 ──────────────────────────────────────

        public ViewTheme FindViewTheme(ViewMode mode)
        {
            if (ViewThemes == null) return null;
            for (int i = 0; i < ViewThemes.Length; i++)
                if (ViewThemes[i].ViewMode == mode) return ViewThemes[i];
            return null;
        }
    }
}
