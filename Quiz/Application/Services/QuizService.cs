using Quiz.Domain.Classes;
using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;
using QuizApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Application.Services
{
    public class QuizService
    {
        private readonly IQuizRepository _quizRepository;
        private readonly IQuizResultRepository _resultRepository;

        public QuizService(
            IQuizRepository quizRepository,
            IQuizResultRepository resultRepository)
        {
            _quizRepository = quizRepository;
            _resultRepository = resultRepository;
        }

        public List<Question> StartQuiz(IQuizStrategy strategy)
        {
            var allQuestions = _quizRepository.GetAllQuestions();
            return strategy.GetQuestions(allQuestions);
        }

        public int CalculateScore(List<Question> questions, List<List<int>> answers)
        {
            int score = 0;

            for (int i = 0; i < questions.Count; i++)
            {
                if (questions[i].IsCorrect(answers[i]))
                    score++;
            }

            return score;
        }

        public List<QuizResult> GetTopWithPlaces(
            QuizCategory category,
            int count)
        {
            var results = _resultRepository
                .GetTopByCategory(category, count);

            var ordered = results
                .OrderByDescending(r => r.FinalMark)
                .ThenBy(r => r.CompletionTime)
                .ToList();

            for (int i = 0; i < ordered.Count; i++)
            {
                ordered[i].Place = i + 1;
            }

            return ordered;
        }

        public int GetUserPlace(
            string login,
            QuizCategory category)
        {
            var allResults = _resultRepository
                .GetTopByCategory(category, int.MaxValue);

            var ordered = allResults
                .OrderByDescending(r => r.FinalMark)
                .ThenBy(r => r.CompletionTime)
                .ToList();

            for (int i = 0; i < ordered.Count; i++)
            {
                if (ordered[i].UserLogin == login)
                    return i + 1;
            }

            return -1;
        }

        public void SaveResult(
            User user,
            QuizCategory category,
            int score,
            TimeSpan completionTime)
        {
            var result = new QuizResult(
                user.Login,
                category,
                score,
                completionTime,
                place: 0
            );

            _resultRepository.Add(result);
        }
    }
}
