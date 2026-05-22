using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace QuizSystem
{
    /// <summary>
    /// 一键生成答题系统完整 UI 层级
    /// 在 Unity Editor 菜单: GameObject > UI > Quiz System (Ink Style)
    /// </summary>
    public static class QuizUIBuilder
    {
#if UNITY_EDITOR
        [MenuItem("GameObject/UI/Quiz System (Ink Style)", false, 200)]
        public static void CreateQuizUI()
        {
            // ---- Canvas ----
            var canvasGo = new GameObject("QuizCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGo.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
            canvasGo.AddComponent<GraphicRaycaster>();

            // Theme
            var theme = canvasGo.AddComponent<InkTheme>();

            // ---- QuizManager ----
            var managerGo = new GameObject("QuizManager");
            managerGo.transform.SetParent(canvasGo.transform, false);
            var manager = managerGo.AddComponent<QuizManager>();

            // ---- Quiz Panel (答题面板) ----
            var quizPanel = CreatePanel(canvasGo.transform, "QuizPanel",
                new Color32(35, 30, 28, 180));

            // 内容容器（居中，限制宽度）
            var content = CreateRect(quizPanel.transform, "Content",
                Vector2.zero, new Vector2(900, 800));

            // 进度条区域
            var progressBar = CreateRect(content.transform, "ProgressBar",
                new Vector2(0, 350), new Vector2(860, 30));
            var progressBg = progressBar.gameObject.AddComponent<Image>();
            progressBg.color = new Color32(80, 75, 70, 120);

            var progressFillGo = CreateRect(progressBar.transform, "Fill",
                Vector2.zero, Vector2.zero);
            progressFillGo.anchorMin = Vector2.zero;
            progressFillGo.anchorMax = Vector2.one;
            progressFillGo.offsetMin = Vector2.zero;
            progressFillGo.offsetMax = Vector2.zero;
            var progressFillImg = progressFillGo.gameObject.AddComponent<Image>();
            progressFillImg.color = new Color32(75, 100, 140, 230);
            progressFillImg.type = Image.Type.Filled;
            progressFillImg.fillMethod = Image.FillMethod.Horizontal;

            // 进度文本
            var progressText = CreateText(content.transform, "ProgressText",
                new Vector2(0, 310), new Vector2(860, 40),
                "第 1 / 10 题", 22, new Color32(180, 175, 168, 255),
                TextAnchor.MiddleRight);

            // 题目文本
            var questionBg = CreateRect(content.transform, "QuestionBg",
                new Vector2(0, 180), new Vector2(860, 200));
            var qBgImg = questionBg.gameObject.AddComponent<Image>();
            qBgImg.color = new Color32(245, 240, 230, 40);

            var questionText = CreateText(questionBg.transform, "QuestionText",
                Vector2.zero, new Vector2(800, 180),
                "题目内容将显示在这里", 30, new Color32(240, 235, 225, 255),
                TextAnchor.MiddleCenter);

            // 选项按钮 x4
            var optionButtons = new QuizOptionButton[4];
            string[] defaultLabels = { "A. 选项一", "B. 选项二", "C. 选项三", "D. 选项四" };
            for (int i = 0; i < 4; i++)
            {
                float y = 20 - i * 80;
                var btnGo = CreateRect(content.transform, $"Option_{i}",
                    new Vector2(0, y), new Vector2(860, 68));

                var btnBg = btnGo.gameObject.AddComponent<Image>();
                btnBg.color = new Color32(245, 240, 230, 217);

                var btn = btnGo.gameObject.AddComponent<Button>();
                btn.targetGraphic = btnBg;

                // 添加 InkButton 水墨动效
                var inkBtn = btnGo.gameObject.AddComponent<InkButton>();
                inkBtn.targetImage = btnBg;

                var optComp = btnGo.gameObject.AddComponent<QuizOptionButton>();
                optComp.backgroundImage = btnBg;

                var label = CreateText(btnGo.transform, "Label",
                    Vector2.zero, new Vector2(800, 60),
                    defaultLabels[i], 24, new Color32(45, 40, 38, 255),
                    TextAnchor.MiddleLeft);
                optComp.labelText = label.GetComponent<Text>();

                optionButtons[i] = optComp;
            }

            // 解析面板
            var explanationPanel = CreateRect(content.transform, "ExplanationPanel",
                new Vector2(0, -310), new Vector2(860, 80));
            var expBg = explanationPanel.gameObject.AddComponent<Image>();
            expBg.color = new Color32(60, 80, 65, 160);
            explanationPanel.gameObject.SetActive(false);

            var explanationText = CreateText(explanationPanel.transform, "ExplanationText",
                Vector2.zero, new Vector2(820, 70),
                "解析内容", 20, new Color32(200, 230, 210, 255),
                TextAnchor.MiddleLeft);

            // 下一题按钮
            var nextBtnGo = CreateRect(content.transform, "NextButton",
                new Vector2(0, -380), new Vector2(240, 56));
            var nextBtnBg = nextBtnGo.gameObject.AddComponent<Image>();
            nextBtnBg.color = new Color32(180, 60, 55, 230);
            var nextBtn = nextBtnGo.gameObject.AddComponent<Button>();
            nextBtn.targetGraphic = nextBtnBg;
            nextBtnGo.gameObject.AddComponent<InkButton>().targetImage = nextBtnBg;

            var nextBtnText = CreateText(nextBtnGo.transform, "Text",
                Vector2.zero, new Vector2(220, 50),
                "下一题", 26, new Color32(245, 240, 230, 255),
                TextAnchor.MiddleCenter);
            nextBtnGo.gameObject.SetActive(false);

            // ---- Result Panel (结果面板) ----
            var resultPanel = CreatePanel(canvasGo.transform, "ResultPanel",
                new Color32(35, 30, 28, 200));
            resultPanel.SetActive(false);

            var resultContent = CreateRect(resultPanel.transform, "Content",
                Vector2.zero, new Vector2(700, 500));
            var rcBg = resultContent.gameObject.AddComponent<Image>();
            rcBg.color = new Color32(245, 240, 230, 30);

            var resultTitle = CreateText(resultContent.transform, "TitleText",
                new Vector2(0, 160), new Vector2(600, 80),
                "博学多才", 48, new Color32(180, 60, 55, 255),
                TextAnchor.MiddleCenter);

            var resultScore = CreateText(resultContent.transform, "ScoreText",
                new Vector2(0, 60), new Vector2(600, 70),
                "8 / 10", 56, new Color32(240, 235, 225, 255),
                TextAnchor.MiddleCenter);

            var resultDetail = CreateText(resultContent.transform, "DetailText",
                new Vector2(0, -20), new Vector2(600, 60),
                "正确率: 80%\n用时: 2分30秒", 22, new Color32(180, 175, 168, 255),
                TextAnchor.MiddleCenter);

            // 重新答题按钮
            var restartGo = CreateRect(resultContent.transform, "RestartButton",
                new Vector2(-130, -120), new Vector2(220, 56));
            var restartBg = restartGo.gameObject.AddComponent<Image>();
            restartBg.color = new Color32(180, 60, 55, 230);
            var restartBtn = restartGo.gameObject.AddComponent<Button>();
            restartBtn.targetGraphic = restartBg;
            restartGo.gameObject.AddComponent<InkButton>().targetImage = restartBg;
            CreateText(restartGo.transform, "Text", Vector2.zero, new Vector2(200, 50),
                "再试一次", 24, new Color32(245, 240, 230, 255), TextAnchor.MiddleCenter);

            // 关闭按钮
            var closeGo = CreateRect(resultContent.transform, "CloseButton",
                new Vector2(130, -120), new Vector2(220, 56));
            var closeBg = closeGo.gameObject.AddComponent<Image>();
            closeBg.color = new Color32(80, 75, 70, 200);
            var closeBtn = closeGo.gameObject.AddComponent<Button>();
            closeBtn.targetGraphic = closeBg;
            closeGo.gameObject.AddComponent<InkButton>().targetImage = closeBg;
            CreateText(closeGo.transform, "Text", Vector2.zero, new Vector2(200, 50),
                "关闭", 24, new Color32(245, 240, 230, 255), TextAnchor.MiddleCenter);

            // ---- 绑定 QuizUI ----
            var quizUI = canvasGo.AddComponent<QuizUI>();
            quizUI.quizPanel = quizPanel;
            quizUI.resultPanel = resultPanel;
            quizUI.questionText = questionText.GetComponent<Text>();
            quizUI.progressText = progressText.GetComponent<Text>();
            quizUI.progressFill = progressFillImg;
            quizUI.optionButtons = optionButtons;
            quizUI.nextButton = nextBtn;
            quizUI.nextButtonText = nextBtnText.GetComponent<Text>();
            quizUI.explanationPanel = explanationPanel.gameObject;
            quizUI.explanationText = explanationText.GetComponent<Text>();
            quizUI.resultTitleText = resultTitle.GetComponent<Text>();
            quizUI.resultScoreText = resultScore.GetComponent<Text>();
            quizUI.resultDetailText = resultDetail.GetComponent<Text>();
            quizUI.restartButton = restartBtn;
            quizUI.closeButton = closeBtn;

            // 选中新创建的对象
            Selection.activeGameObject = canvasGo;
            Undo.RegisterCreatedObjectUndo(canvasGo, "Create Quiz UI");

            Debug.Log("[QuizSystem] 答题系统 UI 已生成！记得在场景中添加 EventSystem。");
        }

        // ---- 工具方法 ----

        private static GameObject CreatePanel(Transform parent, string name, Color bgColor)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var img = go.AddComponent<Image>();
            img.color = bgColor;
            return go;
        }

        private static RectTransform CreateRect(Transform parent, string name,
            Vector2 anchoredPos, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;
            return rect;
        }

        private static RectTransform CreateText(Transform parent, string name,
            Vector2 anchoredPos, Vector2 size, string content,
            int fontSize, Color color, TextAnchor alignment)
        {
            var rect = CreateRect(parent, name, anchoredPos, size);
            var text = rect.gameObject.AddComponent<Text>();
            text.text = content;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return rect;
        }
#endif
    }
}
