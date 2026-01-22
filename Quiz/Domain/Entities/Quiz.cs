using QuizApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Domain.Entities
{
    public class Quiz
    {
        public QuizCategory QuizCategory { get; set; }
        public List<Question> Questions { get; set; }
        public Quiz()
        {
            QuizCategory = new QuizCategory();
            Questions = new List<Question>();
        }
        public Quiz(QuizCategory quizCategory, List<Question> questions)
        {
            QuizCategory = quizCategory;
            Questions = questions;
        }
    }
}
