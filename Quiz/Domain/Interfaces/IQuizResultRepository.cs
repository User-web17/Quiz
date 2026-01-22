using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Domain.Interfaces
{
    public interface IQuizResultRepository
    {
        void Add(QuizResult result);

        List<QuizResult> GetByUser(string login);

        List<QuizResult> GetTopByCategory(
            QuizCategory category,
            int count);
    }
}
