using QuizApp.Domain.Entities;
using QuizApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using QuizApp;

namespace QuizApp.Application.QuizStrategies
{
    public class MixedQuizStrategy : IQuizStrategy
    {
        private readonly int _count;
        private readonly Random _random = new Random();

        public MixedQuizStrategy(int count)
        {
            _count = count;
        }

        public List<Question> GetQuestions(IEnumerable<Question> source)
        {
            var list = source.ToList();

            if (list.Count < _count)
                throw new Exception("Not enough questions for mixed quiz");

            return list
                .OrderBy(_ => _random.Next())
                .Take(_count)
                .ToList();

        }
    }
}
