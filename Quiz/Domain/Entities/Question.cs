using QuizApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Domain.Entities
{
    public abstract class Question
    {
        public int Id { get; protected set; }
        public string Title { get; protected set; }
        public QuizCategory QuizCategory { get; protected set; }
        public IReadOnlyList<string> Answers => _answers;

        protected List<string> _answers;

        protected Question(
            string title,
            QuizCategory quizCategory,
            List<string> answers)
        {
            Title = title;
            QuizCategory = quizCategory;
            _answers = answers;
        }

        public void ChangeTitle(string title)
        {
            Title = title;
        }

        public void ChangeCategory(QuizCategory category)
        {
            QuizCategory = category;
        }

        public void ChangeAnswers(List<string> answers)
        {
            _answers = answers;
        }

        public abstract bool IsCorrect(List<int> selectedAnswers);
    }
}
