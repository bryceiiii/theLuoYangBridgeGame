using System;
using UnityEngine;

namespace QuizSystem
{
    /// <summary>
    /// 答题系统事件中心 —— 解耦 UI 与逻辑
    /// 外部系统可监听这些事件来响应答题流程
    /// </summary>
    public static class QuizEvents
    {
        /// <summary>答题开始</summary>
        public static event Action OnQuizStarted;

        /// <summary>题目切换 (当前索引, 总数, 题目数据)</summary>
        public static event Action<int, int, QuizQuestion> OnQuestionChanged;

        /// <summary>玩家作答 (题目, 选择索引, 是否正确)</summary>
        public static event Action<QuizQuestion, int, bool> OnAnswerSubmitted;

        /// <summary>答题结束 (结果)</summary>
        public static event Action<QuizResult> OnQuizFinished;

        /// <summary>答题系统关闭</summary>
        public static event Action OnQuizClosed;

        // ---- 内部触发方法 ----

        internal static void RaiseQuizStarted()
        {
            OnQuizStarted?.Invoke();
        }

        internal static void RaiseQuestionChanged(int index, int total, QuizQuestion q)
        {
            OnQuestionChanged?.Invoke(index, total, q);
        }

        internal static void RaiseAnswerSubmitted(QuizQuestion q, int selected, bool correct)
        {
            OnAnswerSubmitted?.Invoke(q, selected, correct);
        }

        internal static void RaiseQuizFinished(QuizResult result)
        {
            OnQuizFinished?.Invoke(result);
        }

        internal static void RaiseQuizClosed()
        {
            OnQuizClosed?.Invoke();
        }

        /// <summary>
        /// 清除所有监听（场景切换时建议调用）
        /// </summary>
        public static void ClearAll()
        {
            OnQuizStarted = null;
            OnQuestionChanged = null;
            OnAnswerSubmitted = null;
            OnQuizFinished = null;
            OnQuizClosed = null;
        }
    }
}
