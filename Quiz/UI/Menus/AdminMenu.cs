using QuizApp.Application.Services;
using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;
using QuizApp.Domain.Interfaces;

namespace QuizApp.UI.Menus
{
    public class AdminMenu
    {
        Random random = new Random();

        private readonly IQuizRepository _quizRepository;
        private readonly IQuizResultRepository _resultRepository;

        public AdminMenu(
            IQuizRepository quizRepository,
            IQuizResultRepository resultRepository)
        {
            _quizRepository = quizRepository;
            _resultRepository = resultRepository;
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
                Console.WriteLine("5. Generate questions");
                Console.WriteLine("6. View Top-20 results by category");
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
                        case "5": GenerateQuestions(); break;
                        case "6": ShowTopResults(); break;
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
            Console.WriteLine("Question created");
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
            Console.WriteLine("Question updated");
        }

        private void DeleteQuestion()
        {
            Console.Write("Question title to delete: ");
            var title = Console.ReadLine()!;

            var question = _quizRepository.GetQuestionByTitle(title)
                ?? throw new Exception("Question not found");

            _quizRepository.DeleteQuestion(question.Id);
            Console.WriteLine("Question deleted");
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

        private void GenerateQuestions()
        {
            Console.WriteLine("Choose category for generated questions:");
            var category = ReadCategory();

            const int QUESTIONS_COUNT = 20;

            for (int i = 1; i <= QUESTIONS_COUNT; i++)
            {
                string title = $"Auto Question {category} #{i}";

                if (_quizRepository.IsQuestionExist(title))
                    continue;

                int answersCount = random.Next(3, 6);
                var answers = new List<string>();

                for (int a = 0; a < answersCount; a++)
                    answers.Add($"Answer {a + 1}");

                bool multiple = random.Next(2) == 1;

                Question question;

                if (multiple)
                {
                    int correctCount = random.Next(1, answersCount);
                    var correctIndexes = Enumerable
                        .Range(0, answersCount)
                        .OrderBy(_ => random.Next())
                        .Take(correctCount)
                        .ToList();

                    question = new MultipleAnswerQuestion(
                        title,
                        category,
                        answers,
                        correctIndexes
                    );
                }
                else
                {
                    int correctIndex = random.Next(answersCount);

                    question = new SingleAnswerQuestion(
                        title,
                        category,
                        answers,
                        correctIndex
                    );
                }

                _quizRepository.CreateQuestion(question);
            }

            Console.WriteLine("20 questions generated successfully");
        }

        private void ShowTopResults()
        {
            Console.WriteLine("Choose category:");
            var category = ReadCategory();

            var results = _resultRepository.GetTopByCategory(category, 20);

            if (results.Count == 0)
            {
                Console.WriteLine("No results for this category yet.");
                return;
            }

            Console.WriteLine($"\n--- TOP 20 ({category}) ---");

            int place = 1;
            foreach (var r in results)
            {
                Console.WriteLine(
                    $"{place++}. {r.UserLogin} | " +
                    $"Score: {r.FinalMark} | " +
                    $"Time: {r.CompletionTime.TotalSeconds}s"
                );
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
