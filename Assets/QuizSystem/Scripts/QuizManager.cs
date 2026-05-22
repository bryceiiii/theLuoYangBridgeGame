using System.Collections.Generic;
using UnityEngine;

namespace QuizSystem
{
    /// <summary>
    /// 答题系统核心管理器
    /// 负责题库加载、答题流程控制、计分
    /// 挂载到场景中任意 GameObject 即可工作
    /// </summary>
    public class QuizManager : MonoBehaviour
    {
        // ============ 配置 ============
        [Header("题库配置")]
        [Tooltip("Resources 文件夹下的 JSON 题库文件名（不含扩展名）")]
        public string questionBankName = "QuizQuestions";

        [Tooltip("每轮答题数量，0 表示全部")]
        public int questionsPerRound = 0;

        [Tooltip("是否随机打乱题目顺序")]
        public bool shuffleQuestions = true;

        // ============ 运行时状态 ============
        private List<QuizQuestion> _currentQuestions;
        private int _currentIndex;
        private QuizResult _result;
        private float _startTime;
        private bool _isRunning;

        public bool IsRunning => _isRunning;
        public int CurrentIndex => _currentIndex;
        public int TotalCount => _currentQuestions?.Count ?? 0;
        public QuizQuestion CurrentQuestion =>
            _currentQuestions != null && _currentIndex < _currentQuestions.Count
                ? _currentQuestions[_currentIndex]
                : null;

        // ============ 单例（可选） ============
        private static QuizManager _instance;
        public static QuizManager Instance
        {
            get
            {
                if (_instance == null)
                    _instance = FindAnyObjectByType<QuizManager>();
                return _instance;
            }
        }

        private void Awake()
        {
            if (_instance == null) _instance = this;
        }

        // ============ 公开接口 ============

        /// <summary>
        /// 开始答题（使用 Inspector 中配置的题库）
        /// </summary>
        public void StartQuiz()
        {
            var bank = LoadQuestionBank(questionBankName);
            if (bank == null || bank.questions.Count == 0)
            {
                Debug.LogError("[QuizSystem] 题库为空或加载失败: " + questionBankName);
                return;
            }
            StartQuizWithQuestions(bank.questions);
        }

        /// <summary>
        /// 用外部传入的题目列表开始答题
        /// </summary>
        public void StartQuizWithQuestions(List<QuizQuestion> questions)
        {
            _currentQuestions = new List<QuizQuestion>(questions);

            if (shuffleQuestions)
                Shuffle(_currentQuestions);

            if (questionsPerRound > 0 && questionsPerRound < _currentQuestions.Count)
                _currentQuestions = _currentQuestions.GetRange(0, questionsPerRound);

            _currentIndex = 0;
            _result = new QuizResult { totalCount = _currentQuestions.Count };
            _startTime = Time.time;
            _isRunning = true;

            QuizEvents.RaiseQuizStarted();
            ShowCurrentQuestion();
        }

        /// <summary>
        /// 提交答案
        /// </summary>
        public void SubmitAnswer(int selectedIndex)
        {
            if (!_isRunning || _currentIndex >= _currentQuestions.Count) return;

            var q = _currentQuestions[_currentIndex];
            bool correct = selectedIndex == q.correctIndex;

            if (correct) _result.correctCount++;

            _result.records.Add(new AnswerRecord
            {
                questionId = q.id,
                selectedIndex = selectedIndex,
                isCorrect = correct
            });

            QuizEvents.RaiseAnswerSubmitted(q, selectedIndex, correct);
        }

        /// <summary>
        /// 进入下一题（通常在 UI 展示答案反馈后调用）
        /// </summary>
        public void NextQuestion()
        {
            if (!_isRunning) return;

            _currentIndex++;

            if (_currentIndex >= _currentQuestions.Count)
            {
                FinishQuiz();
            }
            else
            {
                ShowCurrentQuestion();
            }
        }

        /// <summary>
        /// 强制结束答题
        /// </summary>
        public void ForceFinish()
        {
            if (_isRunning) FinishQuiz();
        }

        /// <summary>
        /// 关闭答题系统（UI 隐藏后调用）
        /// </summary>
        public void CloseQuiz()
        {
            _isRunning = false;
            QuizEvents.RaiseQuizClosed();
        }

        // ============ 内部方法 ============

        private void ShowCurrentQuestion()
        {
            var q = _currentQuestions[_currentIndex];
            QuizEvents.RaiseQuestionChanged(_currentIndex, _currentQuestions.Count, q);
        }

        private void FinishQuiz()
        {
            _isRunning = false;
            _result.elapsedTime = Time.time - _startTime;
            _result.accuracy = _result.totalCount > 0
                ? (float)_result.correctCount / _result.totalCount
                : 0f;
            QuizEvents.RaiseQuizFinished(_result);
        }

        private QuizBank LoadQuestionBank(string resourceName)
        {
            var textAsset = Resources.Load<TextAsset>(resourceName);
            if (textAsset == null)
            {
                Debug.LogError("[QuizSystem] 找不到题库资源: Resources/" + resourceName);
                return null;
            }
            return JsonUtility.FromJson<QuizBank>(textAsset.text);
        }

        private static void Shuffle<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
