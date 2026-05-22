using System;
using System.Collections.Generic;
using UnityEngine;

namespace QuizSystem
{
    /// <summary>
    /// 单道题目的数据结构
    /// </summary>
    [Serializable]
    public class QuizQuestion
    {
        public string id;
        public string question;
        public string[] options;
        public int correctIndex;
        public string explanation;
    }

    /// <summary>
    /// 题库数据（JSON 反序列化用）
    /// </summary>
    [Serializable]
    public class QuizBank
    {
        public List<QuizQuestion> questions = new List<QuizQuestion>();
    }

    /// <summary>
    /// 答题结果记录
    /// </summary>
    [Serializable]
    public class QuizResult
    {
        public int totalCount;
        public int correctCount;
        public float accuracy;
        public float elapsedTime;
        public List<AnswerRecord> records = new List<AnswerRecord>();
    }

    /// <summary>
    /// 单题作答记录
    /// </summary>
    [Serializable]
    public class AnswerRecord
    {
        public string questionId;
        public int selectedIndex;
        public bool isCorrect;
    }
}
