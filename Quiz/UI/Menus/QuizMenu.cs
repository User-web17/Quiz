using QuizApp.Application.QuizStrategies;
using QuizApp.Application.Services;
using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;
using QuizApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.UI.Menus
{
    public class QuizMenu
    {
        private readonly QuizService _quizService;

        public QuizMenu(QuizService quizService)
        {
            _quizService = quizService;
        }

        public void Start(User user)
        {
            Console.WriteLine("Choose category:");
            var categories = Enum.GetValues<QuizCategory>();

            for (int i = 0; i < categories.Length; i++)
                Console.WriteLine($"{i + 1}. {categories[i]}");

            Console.WriteLine($"{categories.Length + 1}. Mixed");

            int choice = int.Parse(Console.ReadLine()!);

            IQuizStrategy strategy = choice == categories.Length + 1
                ? new MixedQuizStrategy(20)
                : new CategoryQuizStrategy(categories[choice - 1], 20);

            var questions = _quizService.StartQuiz(strategy);
            var answers = new List<List<int>>();

            var start = DateTime.Now;

            foreach (var q in questions)
            {
                Console.WriteLine(q.Title);
                for (int i = 0; i < q.Answers.Count; i++)
                    Console.WriteLine($"{i}. {q.Answers[i]}");

                Console.Write("Your answer (comma separated): ");
                var input = Console.ReadLine()!;
                answers.Add(input.Split(',').Select(int.Parse).ToList());
            }

            var score = _quizService.CalculateScore(questions, answers);
            var time = DateTime.Now - start;

            var category = choice == categories.Length + 1
                ? questions.First().QuizCategory
                : categories[choice - 1];

            _quizService.SaveResult(user, category, score, time);

            Console.WriteLine($"Score: {score}/20");
            Console.WriteLine($"Time: {time.TotalSeconds} sec");
        }
    }
}
