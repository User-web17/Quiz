using QuizApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace QuizApp.Domain.Entities
{
    public class SingleAnswerQuestion : Question
    {
        private int _correctIndex;
        public int CorrectIndex => _correctIndex;

        public SingleAnswerQuestion(
            string title,
            QuizCategory category,
            List<string> answers,
            int correctIndex)
            : base(title, category, answers)
        {
            _correctIndex = correctIndex;
        }

        public override bool IsCorrect(List<int> selectedAnswers)
        {
            return selectedAnswers.Count == 1 && selectedAnswers[0] == _correctIndex;
        }
    }
}
