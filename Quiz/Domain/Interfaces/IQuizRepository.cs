using Quiz.Domain.Classes;
using QuizApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Domain.Interfaces
{
    public interface IQuizRepository
    {
        Question? GetQuestionById(int id);
        Question? GetQuestionByTitle(string title);

        bool IsQuestionExist(string title);

        void CreateQuestion(Question question);
        void UpdateQuestion(Question question);
        void DeleteQuestion(int id);

        List<Question> GetAllQuestions();
    }
}
