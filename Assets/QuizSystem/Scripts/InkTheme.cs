using UnityEngine;

namespace QuizSystem
{
    /// <summary>
    /// 国风水墨风格 UI 自动配置工具
    /// 挂载到 Canvas 根物体上，运行时自动对子物体应用水墨主题色
    /// 也可在 Editor 中右键执行 Apply Theme
    /// </summary>
    public class InkTheme : MonoBehaviour
    {
        [Header("=== 国风水墨主题配色 ===")]

        [Tooltip("主背景 — 宣纸米白")]
        public Color paperColor = new Color32(245, 240, 230, 220);

        [Tooltip("主文字 — 浓墨")]
        public Color inkBlack = new Color32(45, 40, 38, 255);

        [Tooltip("副文字 — 淡墨")]
        public Color inkGray = new Color32(100, 95, 88, 255);

        [Tooltip("强调色 — 朱砂红")]
        public Color vermilion = new Color32(180, 60, 55, 255);

        [Tooltip("正确 — 松石绿")]
        public Color pineGreen = new Color32(85, 165, 110, 230);

        [Tooltip("错误 — 胭脂红")]
        public Color rougeRed = new Color32(185, 70, 65, 230);

        [Tooltip("按钮边框 — 焦墨")]
        public Color borderInk = new Color32(60, 55, 50, 200);

        [Tooltip("进度条 — 靛青")]
        public Color indigoBlue = new Color32(75, 100, 140, 230);

        [Tooltip("面板底纹 — 半透明墨色")]
        public Color panelOverlay = new Color32(35, 30, 28, 160);

        /// <summary>
        /// 获取场景中的主题实例
        /// </summary>
        public static InkTheme Get()
        {
            return FindAnyObjectByType<InkTheme>();
        }
    }
}
