# 国风水墨答题系统 (Quiz System - Ink Style)

一个轻量、模块化的 Unity 答题系统，采用国风水墨视觉风格，可独立运行，也可快速合并到现有项目中。

---

## 目录结构

```
QuizSystem/
├── Scripts/
│   ├── QuizData.cs            # 数据结构（题目、题库、答题结果）
│   ├── QuizEvents.cs          # 事件中心（解耦逻辑与 UI）
│   ├── QuizManager.cs         # 核心管理器（题库加载、流程控制、计分）
│   ├── QuizUI.cs              # UI 控制器（监听事件驱动界面）
│   ├── QuizOptionButton.cs    # 选项按钮组件（状态、配色）
│   ├── InkButton.cs           # 水墨按钮动效（悬停/点击动画）
│   ├── InkTheme.cs            # 水墨主题配色方案
│   └── QuizLauncher.cs        # 启动入口（可绑定按钮 OnClick）
├── Editor/
│   └── QuizUIBuilder.cs       # 一键生成 UI 层级（Editor 菜单工具）
├── Resources/
│   └── QuizQuestions.json      # 示例题库（10 道中国文化题）
├── Art/
│   ├── Fonts/                  # 放置国风字体（如：站酷仓耳渔阳体）
│   ├── Textures/               # 放置水墨纹理素材
│   └── Materials/              # 放置自定义材质
├── Prefabs/                    # 可选：保存生成的 UI 预制体
└── Scenes/                     # 可选：示例场景
```

---

## 架构说明

```
┌──────────────┐     事件驱动      ┌────────────┐
│ QuizManager  │ ──────────────▶  │  QuizUI    │
│  (流程控制)   │   QuizEvents    │  (界面显示)  │
└──────────────┘                  └────────────┘
       │                                │
       │  数据                          │  组件
       ▼                                ▼
┌──────────────┐               ┌────────────────┐
│  QuizData    │               │ QuizOptionButton│
│  (题目/结果)  │               │ InkButton      │
└──────────────┘               │ InkTheme       │
                               └────────────────┘
```

**核心设计原则：**

- **事件驱动**：`QuizManager` 和 `QuizUI` 通过 `QuizEvents` 通信，完全解耦
- **零依赖**：不依赖任何第三方插件，纯 Unity UI + C# 实现
- **命名空间隔离**：所有代码在 `QuizSystem` 命名空间下，不会与你的项目冲突

---

## 快速开始（独立运行）

### 1. 导入文件

将整个 `QuizSystem` 文件夹拖入你的 Unity 项目 `Assets/` 目录下。

### 2. 一键生成 UI

在 Unity 菜单栏点击：

```
GameObject > UI > Quiz System (Ink Style)
```

这将自动在场景中创建完整的答题 UI 层级，包括：
- Canvas + QuizManager
- 答题面板（题目、选项按钮 x4、解析、下一题按钮）
- 结果面板（成绩、重试、关闭按钮）
- 所有组件引用自动绑定

### 3. 确保场景中有 EventSystem

如果场景中没有 `EventSystem`，右键 Hierarchy：

```
UI > Event System
```

### 4. 运行测试

点击 Play，通过代码或按钮调用 `QuizManager.Instance.StartQuiz()` 即可开始答题。

---

## 合并到现有项目教程

### 方法一：直接拷贝文件夹（推荐）

**步骤：**

1. **复制文件夹**

   将 `QuizSystem/` 整个文件夹复制到你的项目 `Assets/` 下任意位置，例如：
   ```
   Assets/Plugins/QuizSystem/
   Assets/ThirdParty/QuizSystem/
   Assets/Modules/QuizSystem/
   ```

2. **放置题库文件**

   确保 `QuizQuestions.json` 位于 `Resources/` 文件夹中。如果你的项目已有 `Resources` 文件夹，将 JSON 文件移入即可：
   ```
   Assets/Resources/QuizQuestions.json
   ```

   > **注意**：Unity 的 `Resources.Load` 会搜索项目中所有 `Resources` 文件夹。

3. **生成 UI**

   在你的场景中通过菜单 `GameObject > UI > Quiz System (Ink Style)` 生成 UI。如果你的场景已有 Canvas，生成后可以将答题面板拖入你现有的 Canvas 下。

4. **触发答题**

   在你的代码中启动答题系统：
   ```csharp
   using QuizSystem;

   // 方式 1：使用默认题库
   QuizManager.Instance.StartQuiz();

   // 方式 2：使用自定义题目
   var questions = new List<QuizQuestion> { ... };
   QuizManager.Instance.StartQuizWithQuestions(questions);
   ```

   或者给场景中的按钮添加 `QuizLauncher` 组件，绑定 `Launch()` 方法到 `OnClick`。

### 方法二：做成 Prefab

1. 完成「方法一」中的文件拷贝
2. 用菜单生成 UI 后，将 `QuizCanvas` 拖入 `QuizSystem/Prefabs/` 文件夹保存为 Prefab
3. 之后在任何场景中拖入该 Prefab 即可使用

---

## 监听答题事件（与你的游戏逻辑集成）

答题系统通过 `QuizEvents` 广播所有关键事件，你可以在自己的脚本中监听：

```csharp
using QuizSystem;
using UnityEngine;

public class MyGameIntegration : MonoBehaviour
{
    private void OnEnable()
    {
        // 答题开始
        QuizEvents.OnQuizStarted += HandleStart;

        // 每次作答
        QuizEvents.OnAnswerSubmitted += HandleAnswer;

        // 答题结束（获取最终成绩）
        QuizEvents.OnQuizFinished += HandleFinish;

        // 答题系统关闭
        QuizEvents.OnQuizClosed += HandleClosed;
    }

    private void OnDisable()
    {
        QuizEvents.OnQuizStarted -= HandleStart;
        QuizEvents.OnAnswerSubmitted -= HandleAnswer;
        QuizEvents.OnQuizFinished -= HandleFinish;
        QuizEvents.OnQuizClosed -= HandleClosed;
    }

    private void HandleStart()
    {
        Debug.Log("答题开始，暂停游戏...");
        Time.timeScale = 0f; // 示例：暂停游戏
    }

    private void HandleAnswer(QuizQuestion q, int selected, bool correct)
    {
        if (correct)
            Debug.Log("答对了！可以给玩家加分或触发剧情");
        else
            Debug.Log("答错了！可以扣血或其他惩罚");
    }

    private void HandleFinish(QuizResult result)
    {
        Debug.Log($"答题结束！正确率: {result.accuracy * 100}%");

        // 示例：根据成绩解锁内容
        if (result.accuracy >= 0.8f)
            Debug.Log("解锁隐藏关卡！");
    }

    private void HandleClosed()
    {
        Debug.Log("答题系统关闭，恢复游戏...");
        Time.timeScale = 1f;
    }
}
```

---

## 自定义题库

### JSON 格式

```json
{
    "questions": [
        {
            "id": "unique_id",
            "question": "题目文本",
            "options": ["选项A", "选项B", "选项C", "选项D"],
            "correctIndex": 0,
            "explanation": "答案解析（可选）"
        }
    ]
}
```

### 动态加载题库

```csharp
// 从服务器下载 JSON 后解析
string json = await FetchFromServer();
var bank = JsonUtility.FromJson<QuizBank>(json);
QuizManager.Instance.StartQuizWithQuestions(bank.questions);
```

---

## 自定义国风水墨样式

### 替换字体

1. 将国风字体文件（.ttf / .otf）放入 `Art/Fonts/`
2. 推荐字体：站酷仓耳渔阳体、方正清刻本悦宋、思源宋体
3. 在 Unity 中选中所有 Text 组件，替换 Font 属性

### 替换按钮背景纹理

1. 准备水墨风格的 Sprite 图片（建议使用 9-Slicing）：
   - 宣纸纹理底图
   - 毛笔笔触边框
   - 墨点/印章装饰
2. 放入 `Art/Textures/`
3. 将 Image 组件的 Source Image 替换为你的水墨 Sprite

### 调整主题配色

选中场景中带 `InkTheme` 组件的 Canvas，在 Inspector 中直接修改主题色：

| 颜色名        | 默认值       | 用途           |
|-------------|-----------|--------------|
| paperColor  | #F5F0E6DC | 宣纸背景         |
| inkBlack    | #2D2826   | 主要文字         |
| vermilion   | #B43C37   | 强调色/按钮       |
| pineGreen   | #55A56EE6 | 正确反馈         |
| rougeRed    | #B94641E6 | 错误反馈         |
| indigoBlue  | #4B648CE6 | 进度条          |

---

## 常见集成场景

### 场景一：NPC 对话触发答题

```csharp
// 在你的对话系统中
public void OnDialogueNode(string nodeId)
{
    if (nodeId == "quiz_trigger")
    {
        QuizManager.Instance.StartQuiz();
    }
}
```

### 场景二：答题解锁门/机关

```csharp
QuizEvents.OnQuizFinished += (result) =>
{
    if (result.accuracy >= 0.6f)
        door.Open();
    else
        ShowHint("答对更多题目才能通过...");
};
```

### 场景三：限时答题挑战

```csharp
// QuizManager Inspector 中设置
questionsPerRound = 5;
shuffleQuestions = true;

// 自行实现倒计时，超时调用
QuizManager.Instance.ForceFinish();
```

---

## 注意事项

- 所有脚本位于 `QuizSystem` 命名空间下，不会与你的代码冲突
- `Editor/` 文件夹下的脚本仅在编辑器中运行，不会打包到构建中
- 场景切换时建议调用 `QuizEvents.ClearAll()` 清理事件监听
- 如果你的项目使用 TextMeshPro，可将 `Text` 组件替换为 `TMP_Text`，仅需修改 `QuizUI.cs` 和 `QuizOptionButton.cs` 中的类型声明

---

## 兼容性

- Unity 2020.3 LTS 及以上
- 支持 PC / Mobile / WebGL
- 不依赖任何第三方插件
