using QuizApp.Application.Services;
using QuizApp.Infrastructure.SQLite;
using QuizApp.Infrastructure.SQLite.Repositories;
using QuizApp.UI.Menus;

namespace QuizApp.UI
{
    public class Program
    {
        Random random = new Random();
        static void Main(string[] args)
        {
            var db = new SQLiteDBContext("quiz.db");

            var userRepo = new SQLiteUserRepository(db);
            var quizRepo = new SQLiteQuizRepository(db);
            var resultRepo = new SQLiteQuizResultRepository(db);

            var authService = new AuthService(userRepo);
            var quizService = new QuizService(quizRepo, resultRepo);

            var user = new AuthMenu(authService).Show();

            if (!user.IsAdmin)
            {
                new AdminMenu(quizRepo, resultRepo).Show();
                return;
            }


            var quizMenu = new QuizMenu(quizService);

            while (true)
            {
                Console.WriteLine("1. Start quiz");
                Console.WriteLine("2. Exit");

                var choice = Console.ReadLine();
                if (choice == "1") quizMenu.Start(user);
                else break;
            }
        }
    }
}
