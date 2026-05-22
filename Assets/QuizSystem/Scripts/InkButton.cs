using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace QuizSystem
{
    /// <summary>
    /// 国风水墨按钮效果
    /// 挂载到任意 UI Button 上，实现水墨晕染的悬停/点击动画
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class InkButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [Header("目标 Image（按钮背景）")]
        public Image targetImage;

        [Header("水墨动效参数")]
        [Tooltip("悬停时缩放")]
        public float hoverScale = 1.05f;

        [Tooltip("点击时缩放")]
        public float pressScale = 0.96f;

        [Tooltip("动画速度")]
        public float animSpeed = 8f;

        [Header("墨色渐变")]
        public Color normalTint = new Color(0.96f, 0.94f, 0.90f, 0.85f);
        public Color hoverTint = new Color(0.92f, 0.89f, 0.83f, 0.95f);
        public Color pressTint = new Color(0.85f, 0.82f, 0.76f, 1.0f);

        private Vector3 _originalScale;
        private float _targetScale = 1f;
        private Color _targetColor;
        private RectTransform _rect;

        // 获取对应的 QuizOptionButton 以检查是否为锁定状态
        private QuizOptionButton _optionButton;

        private void Awake()
        {
            _rect = GetComponent<RectTransform>();
            _originalScale = _rect.localScale;
            _targetColor = normalTint;

            if (targetImage == null)
                targetImage = GetComponent<Image>();

            _optionButton = GetComponent<QuizOptionButton>();
        }

        private void Update()
        {
            // 若为答题选项，且在反馈阶段被锁定，则不进行水墨颜色刷新跳动，强制保留 QuizOptionButton 设置的颜色
            if (_optionButton != null && _optionButton.IsLocked())
            {
                // 仅应用缩放平滑动画，颜色由 QuizOptionButton 的 SetState 决定，不在此覆盖
                Vector3 lockedDesired = _originalScale * _targetScale;
                _rect.localScale = Vector3.Lerp(_rect.localScale, lockedDesired, Time.unscaledDeltaTime * animSpeed);
                return;
            }

            // 平滑缩放
            Vector3 desired = _originalScale * _targetScale;
            _rect.localScale = Vector3.Lerp(_rect.localScale, desired, Time.unscaledDeltaTime * animSpeed);

            // 平滑颜色
            if (targetImage != null)
                targetImage.color = Color.Lerp(targetImage.color, _targetColor, Time.unscaledDeltaTime * animSpeed);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _targetScale = hoverScale;
            _targetColor = hoverTint;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _targetScale = 1f;
            _targetColor = normalTint;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _targetScale = pressScale;
            _targetColor = pressTint;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _targetScale = hoverScale;
            _targetColor = hoverTint;
        }
    }
}
