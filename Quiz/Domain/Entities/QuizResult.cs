using QuizApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Domain.Entities
{
    public class QuizResult
    {
        public string UserLogin { get; set; }
        public QuizCategory QuizCategory { get; set; }
        public int FinalMark { get; set; }
        public TimeSpan CompletionTime { get; set; }
        public int Place { get; set; }

        public QuizResult(string userLogin, 
            QuizCategory quizCategory,
            int finalMark,
            TimeSpan completionTime,
            int place)
        {
            UserLogin = userLogin;
            QuizCategory = quizCategory;
            FinalMark = finalMark;
            CompletionTime = completionTime;
            Place = place;
        }
        public override string ToString()
        {
            return $"--- Result ---\n" +
                $"Category: {QuizCategory}\n" +
                $"Final mark: {FinalMark}\n" +
                $"Completion time: {CompletionTime.TotalSeconds}\n" +
                $"Place: {Place}";
        }
    }
}
