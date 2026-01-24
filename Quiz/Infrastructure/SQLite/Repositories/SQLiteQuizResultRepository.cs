using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;
using QuizApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Infrastructure.SQLite.Repositories
{
    public class SQLiteQuizResultRepository : IQuizResultRepository
    {
        private readonly SQLiteDBContext _context;

        public SQLiteQuizResultRepository(SQLiteDBContext context)
        {
            _context = context;
        }

        public void Add(QuizResult result)
        {
            using var con = _context.CreateConnection();
            using var cmd = con.CreateCommand();

            cmd.CommandText =
                """
                INSERT INTO QuizResults
                (UserLogin, Category, Score, CompletionTimeSeconds, CreatedAt)
                VALUES (@login, @cat, @score, @time, CURRENT_TIMESTAMP)
                """;

            cmd.Parameters.AddWithValue("@login", result.UserLogin);
            cmd.Parameters.AddWithValue("@cat", (int)result.QuizCategory);
            cmd.Parameters.AddWithValue("@score", result.FinalMark);
            cmd.Parameters.AddWithValue(
                "@time",
                (int)result.CompletionTime.TotalSeconds
            );

            cmd.ExecuteNonQuery();
        }

        public List<QuizResult> GetByUser(string login)
        {
            using var con = _context.CreateConnection();
            using var cmd = con.CreateCommand();

            cmd.CommandText =
                """
            SELECT Category, Score, CompletionTimeSeconds
            FROM QuizResults
            WHERE UserLogin = @login
            ORDER BY CreatedAt DESC
            """;

            cmd.Parameters.AddWithValue("@login", login);

            using var reader = cmd.ExecuteReader();
            var list = new List<QuizResult>();

            while (reader.Read())
            {
                list.Add(new QuizResult(
                    login,
                    (QuizCategory)reader.GetInt32(0),
                    reader.GetInt32(1),
                    TimeSpan.FromSeconds(reader.GetInt32(2)),
                    place: 0
                ));
            }

            return list;
        }

        public List<QuizResult> GetTopByCategory(
            QuizCategory category,
            int count)
        {
            using var con = _context.CreateConnection();
            using var cmd = con.CreateCommand();

            cmd.CommandText =
                """
            SELECT UserLogin, Score, CompletionTimeSeconds
            FROM QuizResults
            WHERE Category = @cat
            ORDER BY Score DESC, CompletionTimeSeconds ASC
            LIMIT @count
            """;

            cmd.Parameters.AddWithValue("@cat", (int)category);
            cmd.Parameters.AddWithValue("@count", count);

            using var reader = cmd.ExecuteReader();
            var list = new List<QuizResult>();

            while (reader.Read())
            {
                list.Add(new QuizResult(
                    reader.GetString(0),
                    category,
                    reader.GetInt32(1),
                    TimeSpan.FromSeconds(reader.GetInt32(2)),
                    place: 0
                ));
            }

            return list;
        }
    }
}
