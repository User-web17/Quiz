using QuizApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Domain.Entities
{
    public class MultipleAnswerQuestion : Question
    {
        private readonly HashSet<int> _correctIndexes;
        public IReadOnlyCollection<int> CorrectIndexes => _correctIndexes;

        public MultipleAnswerQuestion(
            string title,
            QuizCategory category,
            List<string> answers,
            List<int> correctIndexes)
            : base(title, category, answers)
        {
            _correctIndexes = new HashSet<int>(correctIndexes);
        }

        // Hash set stores unique elements, and is unordered 

        public override bool IsCorrect(List<int> selectedAnswers)
        {
            if (selectedAnswers == null)
                return false;

            var selectedSet = new HashSet<int>(selectedAnswers);

            return selectedSet.SetEquals(_correctIndexes);
        }
    }
}
