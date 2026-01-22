using QuizApp.Application.Services;
using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;
using QuizApp.Domain.Interfaces;

namespace QuizApp.UI.Menus
{
    public class AdminMenu
    {
        private readonly IQuizRepository _quizRepository;

        public AdminMenu(IQuizRepository quizRepository)
        {
            _quizRepository = quizRepository;
        }

        public void Show()
        {
            while (true)
            {
                Console.WriteLine("\n--- ADMIN MENU ---");
                Console.WriteLine("1. Create question");
                Console.WriteLine("2. Edit question");
                Console.WriteLine("3. Delete question");
                Console.WriteLine("4. List questions");
                Console.WriteLine("0. Exit");

                Console.Write("Choice: ");
                var choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1": CreateQuestion(); break;
                        case "2": EditQuestion(); break;
                        case "3": DeleteQuestion(); break;
                        case "4": ListQuestions(); break;
                        case "0": return;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        private void CreateQuestion()
        {
            Console.Write("Question title: ");
            var title = Console.ReadLine()!;

            if (_quizRepository.IsQuestionExist(title))
                throw new Exception("Question already exists");

            var category = ReadCategory();
            var answers = ReadAnswers();

            Console.Write("Multiple correct answers? (y/n): ");
            bool multiple = Console.ReadLine()!.ToLower() == "y";

            Question question = multiple
                ? new MultipleAnswerQuestion(
                    title,
                    category,
                    answers,
                    ReadCorrectIndexes())
                : new SingleAnswerQuestion(
                    title,
                    category,
                    answers,
                    ReadSingleCorrectIndex());

            _quizRepository.CreateQuestion(question);
            Console.WriteLine("Question created ✔");
        }

        private void EditQuestion()
        {
            Console.Write("Question title to edit: ");
            var title = Console.ReadLine()!;

            var question = _quizRepository.GetQuestionByTitle(title)
                ?? throw new Exception("Question not found");

            Console.Write("New title (enter to skip): ");
            var newTitle = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newTitle))
                question.ChangeTitle(newTitle);

            Console.WriteLine("Change category? (y/n): ");
            if (Console.ReadLine()!.ToLower() == "y")
                question.ChangeCategory(ReadCategory());

            Console.WriteLine("Change answers? (y/n): ");
            if (Console.ReadLine()!.ToLower() == "y")
                question.ChangeAnswers(ReadAnswers());

            _quizRepository.UpdateQuestion(question);
            Console.WriteLine("Question updated ✔");
        }

        private void DeleteQuestion()
        {
            Console.Write("Question title to delete: ");
            var title = Console.ReadLine()!;

            var question = _quizRepository.GetQuestionByTitle(title)
                ?? throw new Exception("Question not found");

            _quizRepository.DeleteQuestion(question.Id);
            Console.WriteLine("Question deleted ✔");
        }

        private void ListQuestions()
        {
            var list = _quizRepository.GetAllQuestions();

            Console.WriteLine("\n--- QUESTIONS ---");
            foreach (var q in list)
            {
                Console.WriteLine($"{q.Id}. {q.Title} [{q.QuizCategory}]");
            }
        }

        private QuizCategory ReadCategory()
        {
            var values = Enum.GetValues<QuizCategory>();

            for (int i = 0; i < values.Length; i++)
                Console.WriteLine($"{i}. {values[i]}");

            Console.Write("Category: ");
            return values[int.Parse(Console.ReadLine()!)];
        }

        private List<string> ReadAnswers()
        {
            var list = new List<string>();

            Console.WriteLine("Enter answers (empty line to stop):");
            while (true)
            {
                var input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) break;
                list.Add(input);
            }

            if (list.Count < 2)
                throw new Exception("At least 2 answers required");

            return list;
        }

        private int ReadSingleCorrectIndex()
        {
            Console.Write("Correct answer index: ");
            return int.Parse(Console.ReadLine()!);
        }

        private List<int> ReadCorrectIndexes()
        {
            Console.Write("Correct indexes (comma separated): ");
            return Console.ReadLine()!
                .Split(',')
                .Select(int.Parse)
                .ToList();
        }
    }
}
