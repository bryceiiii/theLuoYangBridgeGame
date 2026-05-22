using UnityEngine;
using UnityEngine.UI;

namespace QuizSystem
{
    /// <summary>
    /// 单个选项按钮组件
    /// 挂载到选项按钮 Prefab 上
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class QuizOptionButton : MonoBehaviour
    {
        [Header("引用")]
        public Text labelText;
        public Image backgroundImage;
        public Image borderImage;

        [Header("国风水墨配色")]
        public Color normalColor = new Color(0.96f, 0.94f, 0.90f, 0.85f);      // 宣纸色
        public Color hoverColor = new Color(0.90f, 0.88f, 0.82f, 0.95f);        // 微黄
        public Color correctColor = new Color(0.35f, 0.65f, 0.45f, 0.90f);      // 松绿
        public Color wrongColor = new Color(0.72f, 0.28f, 0.25f, 0.90f);        // 朱红
        public Color disabledColor = new Color(0.80f, 0.78f, 0.75f, 0.60f);     // 淡墨灰

        private Button _button;
        private int _optionIndex;
        private System.Action<int> _onClick;

        // 新增：当被锁定为反馈状态时，外部（QuizUI）不应被 Setup/QuestionChanged 覆盖颜色
        private bool _stateLocked = false;

        private void Awake()
        {
            if (backgroundImage != null)
                normalColor = backgroundImage.color;
            _button = GetComponent<Button>();
            _button.onClick.AddListener(OnClicked);
        }

        /// <summary>
        /// 初始化选项
        /// </summary>
        public void Setup(int index, string text, System.Action<int> onClick)
        {
            _optionIndex = index;
            _onClick = onClick;

            string prefix = ((char)('A' + index)).ToString();
            if (labelText != null)
                labelText.text = prefix + ". " + text;

            // 仅当未被锁定为反馈颜色时才重置视觉
            if (!_stateLocked)
            {
                SetState(OptionState.Normal);
                _button.interactable = true;
            }
            else
            {
                // 被锁定时确保不可交互
                _button.interactable = false;
            }
        }

        /// <summary>
        /// 设置按钮视觉状态
        /// </summary>
        public void SetState(OptionState state)
        {
            if (backgroundImage == null) return;

            switch (state)
            {
                case OptionState.Normal:
                    backgroundImage.color = normalColor;
                    break;
                case OptionState.Correct:
                    backgroundImage.color = correctColor;
                    break;
                case OptionState.Wrong:
                    backgroundImage.color = wrongColor;
                    break;
                case OptionState.Disabled:
                    backgroundImage.color = disabledColor;
                    break;
            }
        }

        public void SetInteractable(bool interactable)
        {
            if (_button != null)
                _button.interactable = interactable;
        }

        private void OnClicked()
        {
            _onClick?.Invoke(_optionIndex);
        }

        public enum OptionState
        {
            Normal,
            Correct,
            Wrong,
            Disabled
        }

        // 新增：锁定/解锁状态，供 QuizUI 控制反馈期间不被重置
        public void LockState()
        {
            _stateLocked = true;
            if (_button != null) _button.interactable = false;
        }

        public void UnlockState()
        {
            _stateLocked = false;
        }

        // 供 InkButton 判断是否应停止水墨颜色覆盖
        public bool IsLocked()
        {
            return _stateLocked;
        }
    }
}
