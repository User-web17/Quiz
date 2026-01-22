using System;
using System.Collections.Generic;
using System.Text;
using QuizApp.Domain.Entities;

namespace QuizApp.Domain.Interfaces
{
    public interface IQuizStrategy
    {
        List<Question> GetQuestions(IEnumerable<Question> source);
    }
}
