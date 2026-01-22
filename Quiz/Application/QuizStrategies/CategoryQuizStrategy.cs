using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;
using QuizApp.Domain.Interfaces;
using QuizApp;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Application.QuizStrategies
{
    public class CategoryQuizStrategy : IQuizStrategy
    {
        private readonly QuizCategory _category;
        private readonly int _count;

        public CategoryQuizStrategy(QuizCategory category, int count)
        {
            _category = category;
            _count = count;
        }

        public List<Question> GetQuestions(IEnumerable<Question> source)
        {
            var list = source
                .Where(q => q.QuizCategory == _category)
                .ToList();

            if (list.Count < _count)
                throw new Exception("Not enough questions in this category");

            return list.Take(_count).ToList();

        }
    }
}
