using UnityEngine;
using UnityEngine.EventSystems;

namespace QuizSystem
{
    /// <summary>
    /// 精简版：基于 SpriteRenderer 的水墨按钮效果（用于非 UI 精灵对象）
    /// 挂载到含有 SpriteRenderer 的 GameObject，并配合 Physics2DRaycaster / Collider2D 使用事件。
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class InkSpriteButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [Header("目标 SpriteRenderer（按钮精灵）")]
        public SpriteRenderer targetSprite;

        [Header("水墨动效参数")]
        public float hoverScale = 1.05f;
        public float pressScale = 0.96f;
        public float animSpeed = 8f;

        [Header("墨色渐变")]
        public Color normalTint = new Color(0.96f, 0.94f, 0.90f, 0.85f);
        public Color hoverTint = new Color(0.92f, 0.89f, 0.83f, 0.95f);
        public Color pressTint = new Color(0.85f, 0.82f, 0.76f, 1.0f);

        private Vector3 _originalScale;
        private float _targetScale = 1f;
        private Color _targetColor;
        private Transform _targetTransform;

        private void Awake()
        {
            // 先保证 targetSprite 已被获取（可能在 Inspector 中指定）
            if (targetSprite == null)
                targetSprite = GetComponent<SpriteRenderer>();

            // 缩放应作用在目标精灵的 Transform（若 targetSprite 在子物体上）
            _targetTransform = (targetSprite != null) ? targetSprite.transform : transform;
            _originalScale = _targetTransform.localScale;
            _targetColor = normalTint;
        }

        private void Update()
        {
            // 平滑缩放（使用目标 Transform）
            Vector3 desired = _originalScale * _targetScale;
            if (_targetTransform != null)
                _targetTransform.localScale = Vector3.Lerp(_targetTransform.localScale, desired, Time.unscaledDeltaTime * animSpeed);

            // 平滑颜色（SpriteRenderer）
            if (targetSprite != null)
                targetSprite.color = Color.Lerp(targetSprite.color, _targetColor, Time.unscaledDeltaTime * animSpeed);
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
