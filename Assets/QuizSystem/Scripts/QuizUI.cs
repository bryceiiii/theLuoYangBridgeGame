using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace QuizSystem
{
    /// <summary>
    /// 答题系统 UI 控制器
    /// 监听 QuizEvents 驱动界面显示
    /// </summary>
    public class QuizUI : MonoBehaviour
    {
        // ============ UI 引用 ============
        [Header("面板")]
        public GameObject quizPanel;
        public GameObject resultPanel;

        [Header("题目区域")]
        public Text questionText;
        public Text progressText;
        public Image progressFill;

        [Header("选项区域（放置 4 个 QuizOptionButton）")]
        public QuizOptionButton[] optionButtons;

        [Header("底部按钮")]
        public Button nextButton;
        public Text nextButtonText;

        [Header("解析区域")]
        public GameObject explanationPanel;
        public Text explanationText;

        [Header("结果面板")]
        public Text resultTitleText;
        public Text resultScoreText;
        public Text resultDetailText;
        public Button restartButton;
        public Button closeButton;

        [Header("答题反馈")]
        [Tooltip("选择答案后延迟多久可以点下一题（秒）")]
        public float feedbackDelay = 0.3f;

        [Header("答题音效（可选）")]
        public AudioClip successClip;
        public AudioClip failClip;
        public AudioSource audioSource;

        // ============ 内部状态 ============
        private QuizManager _manager;
        private bool _answered;

        // 记录当前显示的题目索引，和是否正在展示提交后的反馈（防止被外部事件意外重置）
        private int _currentQuestionIndex = -1;
        private bool _isShowingFeedback = false;

        // ============ 生命周期 ============

        private void OnEnable()
        {
            QuizEvents.OnQuizStarted += HandleQuizStarted;
            QuizEvents.OnQuestionChanged += HandleQuestionChanged;
            QuizEvents.OnAnswerSubmitted += HandleAnswerSubmitted;
            QuizEvents.OnQuizFinished += HandleQuizFinished;
        }

        private void OnDisable()
        {
            QuizEvents.OnQuizStarted -= HandleQuizStarted;
            QuizEvents.OnQuestionChanged -= HandleQuestionChanged;
            QuizEvents.OnAnswerSubmitted -= HandleAnswerSubmitted;
            QuizEvents.OnQuizFinished -= HandleQuizFinished;
        }

        private void Start()
        {
            _manager = QuizManager.Instance;

            if (nextButton != null)
                nextButton.onClick.AddListener(OnNextClicked);
            if (restartButton != null)
                restartButton.onClick.AddListener(OnRestartClicked);
            if (closeButton != null)
                closeButton.onClick.AddListener(OnCloseClicked);

            // 若未在 Inspector 指定 AudioSource，尝试从当前物体获取一个
            if (audioSource == null)
                audioSource = GetComponent<AudioSource>();

            // 初始隐藏
            if (quizPanel != null) quizPanel.SetActive(false);
            if (resultPanel != null) resultPanel.SetActive(false);
        }

        // ============ 事件处理 ============

        private void HandleQuizStarted()
        {
            if (quizPanel != null) quizPanel.SetActive(true);
            if (resultPanel != null) resultPanel.SetActive(false);
        }

        private void HandleQuestionChanged(int index, int total, QuizQuestion question)
        {
            // 如果当前正在展示提交反馈，并且收到的是相同题目的刷新事件，忽略重置，保证反馈视觉不被覆盖
            if (_isShowingFeedback && index == _currentQuestionIndex)
            {
                return;
            }

            // 正常进入新题，清理反馈标记并重置状态
            _isShowingFeedback = false;
            _answered = false;
            _currentQuestionIndex = index;

            // 新题到来之前先确保所有 option 解锁，这样 Setup 能重置视觉
            if (optionButtons != null)
            {
                foreach (var opt in optionButtons)
                {
                    if (opt != null) opt.UnlockState();
                }
            }

            // 题目文本
            if (questionText != null)
                questionText.text = question.question;

            // 进度
            if (progressText != null)
                progressText.text = $"第 {index + 1} / {total} 题";
            if (progressFill != null)
                progressFill.fillAmount = (float)(index + 1) / total;

            // 选项（新题目出现时恢复默认样式）
            for (int i = 0; i < optionButtons.Length; i++)
            {
                if (i < question.options.Length)
                {
                    optionButtons[i].gameObject.SetActive(true);
                    optionButtons[i].Setup(i, question.options[i], OnOptionSelected);
                }
                else
                {
                    optionButtons[i].gameObject.SetActive(false);
                }
            }

            // 隐藏解析和下一题按钮（新题目出现，视觉恢复）
            if (explanationPanel != null) explanationPanel.SetActive(false);
            if (nextButton != null) nextButton.gameObject.SetActive(false);
        }

        private void HandleAnswerSubmitted(QuizQuestion question, int selected, bool correct)
        {
            // 标记我们正在显示提交后的反馈，防止外部或重复事件重置界面
            _isShowingFeedback = true;
            if (_manager != null) _currentQuestionIndex = _manager.CurrentIndex;

            // 立刻修改正确/错误选项颜色并禁用交互（颜色会一直保持，直到玩家按下下一题）
            for (int i = 0; i < optionButtons.Length; i++)
            {
                if (!optionButtons[i].gameObject.activeSelf) continue;

                // 先锁定状态，防止随后 Setup 覆盖
                optionButtons[i].LockState();
                optionButtons[i].SetInteractable(false);

                if (i == question.correctIndex)
                    optionButtons[i].SetState(QuizOptionButton.OptionState.Correct); // 绿色
                else if (i == selected && !correct)
                    optionButtons[i].SetState(QuizOptionButton.OptionState.Wrong);   // 红色
                else
                    optionButtons[i].SetState(QuizOptionButton.OptionState.Disabled);
            }

            // 播放答题音效（优先使用指定的 AudioSource，否则使用 PlayClipAtPoint）
            if (correct)
            {
                if (successClip != null)
                {
                    if (audioSource != null) audioSource.PlayOneShot(successClip);
                    else AudioSource.PlayClipAtPoint(successClip, Camera.main != null ? Camera.main.transform.position : Vector3.zero);
                }
            }
            else
            {
                if (failClip != null)
                {
                    if (audioSource != null) audioSource.PlayOneShot(failClip);
                    else AudioSource.PlayClipAtPoint(failClip, Camera.main != null ? Camera.main.transform.position : Vector3.zero);
                }
            }

            // 显示解析
            if (explanationPanel != null && !string.IsNullOrEmpty(question.explanation))
            {
                explanationPanel.SetActive(true);
                if (explanationText != null)
                    explanationText.text = question.explanation;
            }

            // 显示下一题按钮（短延迟），但不会自动切换题目：颜色保持直到玩家点击下一题
            StartCoroutine(ShowNextButtonDelayed(feedbackDelay));
        }

        private void HandleQuizFinished(QuizResult result)
        {
            if (quizPanel != null) quizPanel.SetActive(false);
            if (resultPanel != null) resultPanel.SetActive(true);

            string grade = GetGrade(result.accuracy);

            if (resultTitleText != null)
                resultTitleText.text = grade;

            if (resultScoreText != null)
                resultScoreText.text = $"{result.correctCount} / {result.totalCount}";

            if (resultDetailText != null)
            {
                int minutes = Mathf.FloorToInt(result.elapsedTime / 60);
                int seconds = Mathf.FloorToInt(result.elapsedTime % 60);
                resultDetailText.text =
                    $"正确率: {(result.accuracy * 100):F0}%\n" +
                    $"用时: {minutes}分{seconds}秒";
            }
        }

        // ============ 按钮回调 ============

        private void OnOptionSelected(int index)
        {
            if (_answered || _manager == null) return;
            _answered = true;
            _manager.SubmitAnswer(index);
        }

        private void OnNextClicked()
        {
            // 点击「下一题」时才切换题目 —— 保证颜色一直停留直到玩家按下按钮
            if (_manager != null)
            {
                // 清除反馈标记，允许下一题的 HandleQuestionChanged 正常重置界面
                _isShowingFeedback = false;

                // 在进入下一题前解锁所有选项，确保下一题能正确恢复默认样式
                if (optionButtons != null)
                {
                    foreach (var opt in optionButtons)
                    {
                        if (opt != null) opt.UnlockState();
                    }
                }

                // 隐藏下一题按钮，准备进入下一题（下一题到来时 HandleQuestionChanged 会重置选项视觉）
                if (nextButton != null) nextButton.gameObject.SetActive(false);
                if (explanationPanel != null) explanationPanel.SetActive(false);

                _manager.NextQuestion();
            }
        }

        private void OnRestartClicked()
        {
            if (_manager != null)
                _manager.StartQuiz();
        }

        private void OnCloseClicked()
        {
            if (quizPanel != null) quizPanel.SetActive(false);
            if (resultPanel != null) resultPanel.SetActive(false);
            if (_manager != null) _manager.CloseQuiz();
        }

        // ============ 辅助 ============

        private IEnumerator ShowNextButtonDelayed(float delay)
        {
            yield return new WaitForSeconds(delay);

            if (nextButton != null)
            {
                bool isLast = _manager != null &&
                    _manager.CurrentIndex >= _manager.TotalCount - 1;
                if (nextButtonText != null)
                    nextButtonText.text = isLast ? "查看结果" : "下一题";
                nextButton.gameObject.SetActive(true);
            }
        }

        private string GetGrade(float accuracy)
        {
            if (accuracy >= 0.9f) return "博学多才";
            if (accuracy >= 0.7f) return "学有所成";
            if (accuracy >= 0.5f) return "尚需精进";
            return "再接再厉";
        }
    }
}
