using UnityEngine;

namespace QuizSystem
{
    /// <summary>
    /// 答题系统入口 —— 最简启动方式
    /// 挂到场景中任意按钮的 OnClick 或直接在代码中调用
    /// </summary>
    public class QuizLauncher : MonoBehaviour
    {
        [Tooltip("可选：直接指定 QuizManager，为空则自动查找")]
        public QuizManager quizManager;

        [Tooltip("可选：外部 JSON 题库文本（优先于 QuizManager 中的配置）")]
        public TextAsset externalQuestionBank;

        /// <summary>
        /// 启动答题（可绑定到 Button.OnClick）
        /// </summary>
        public void Launch()
        {
            if (quizManager == null)
                quizManager = QuizManager.Instance;

            if (quizManager == null)
            {
                Debug.LogError("[QuizSystem] 场景中找不到 QuizManager！");
                return;
            }

            if (externalQuestionBank != null)
            {
                var bank = JsonUtility.FromJson<QuizBank>(externalQuestionBank.text);
                quizManager.StartQuizWithQuestions(bank.questions);
            }
            else
            {
                quizManager.StartQuiz();
            }
        }
    }
}
