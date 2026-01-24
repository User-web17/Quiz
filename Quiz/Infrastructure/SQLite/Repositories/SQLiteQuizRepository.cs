using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;
using QuizApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Infrastructure.SQLite.Repositories
{
    // C# and SQLite from Tools -> NuGet -> Microsoft.Data.SQLite
    public class SQLiteQuizRepository : IQuizRepository
    {
        private readonly SQLiteDBContext _context;

        public SQLiteQuizRepository(SQLiteDBContext context)
        {
            _context = context;
        }

        public bool IsQuestionExist(string title)
        {
            using var con = _context.CreateConnection();
            using var cmd = con.CreateCommand();

            cmd.CommandText =
                "SELECT COUNT(*) FROM Questions WHERE Title = @title";
            cmd.Parameters.AddWithValue("@title", title);

            return (long)cmd.ExecuteScalar()! > 0;
        }

        public void CreateQuestion(Question question)
        {
            using var con = _context.CreateConnection();
            using var tx = con.BeginTransaction();

            using var qCmd = con.CreateCommand();
            qCmd.CommandText =
                """
            INSERT INTO Questions (Title, Category, Type)
            VALUES (@title, @category, @type);
            SELECT last_insert_rowid();
            """;

            qCmd.Parameters.AddWithValue("@title", question.Title);
            qCmd.Parameters.AddWithValue("@category", (int)question.QuizCategory);
            qCmd.Parameters.AddWithValue(
                "@type",
                question is MultipleAnswerQuestion ? 1 : 0
            );

            var questionId = (long)qCmd.ExecuteScalar()!;

            List<int> correctIndexes = question switch
            {
                SingleAnswerQuestion s => new() { s.CorrectIndex },
                MultipleAnswerQuestion m => m.CorrectIndexes.ToList(),
                // Anything that didn’t match the cases above, is creating an empty new list
                _ => new()
            };

            for (int i = 0; i < question.Answers.Count; i++)
            {
                
                using var aCmd = con.CreateCommand();
                aCmd.CommandText =
                    """
                INSERT INTO Answers (QuestionId, Text, IsCorrect)
                VALUES (@qid, @text, @correct)
                """;

                aCmd.Parameters.AddWithValue("@qid", questionId);
                aCmd.Parameters.AddWithValue("@text", question.Answers[i]);
                aCmd.Parameters.AddWithValue(
                    "@correct",
                    correctIndexes.Contains(i) ? 1 : 0
                );

                aCmd.ExecuteNonQuery();
            }

            tx.Commit();
        }

        public Question? GetQuestionById(int id)
        {
            using var con = _context.CreateConnection();

            using var qCmd = con.CreateCommand();
            qCmd.CommandText =
                """
            SELECT Title, Category, Type
            FROM Questions
            WHERE Id = @id
            """;
            qCmd.Parameters.AddWithValue("@id", id);

            using var qReader = qCmd.ExecuteReader();
            if (!qReader.Read())
                return null;

            var title = qReader.GetString(0);
            var category = (QuizCategory)qReader.GetInt32(1);
            var type = qReader.GetInt32(2);

            using var aCmd = con.CreateCommand();
            aCmd.CommandText =
                """
            SELECT Text, IsCorrect
            FROM Answers
            WHERE QuestionId = @id
            """;
            aCmd.Parameters.AddWithValue("@id", id);

            using var aReader = aCmd.ExecuteReader();

            var answers = new List<string>();
            var correctIndexes = new List<int>();
            int index = 0;

            while (aReader.Read())
            {
                answers.Add(aReader.GetString(0));
                if (aReader.GetInt32(1) == 1)
                    correctIndexes.Add(index);

                index++;
            }

            return type == 0
                ? new SingleAnswerQuestion(
                    title,
                    category,
                    answers,
                    correctIndexes.Single()
                  )
                : new MultipleAnswerQuestion(
                    title,
                    category,
                    answers,
                    correctIndexes
                  );
        }

        public Question? GetQuestionByTitle(string title)
        {
            using var con = _context.CreateConnection();
            using var cmd = con.CreateCommand();

            cmd.CommandText =
                "SELECT Id FROM Questions WHERE Title = @title";
            cmd.Parameters.AddWithValue("@title", title);

            var id = cmd.ExecuteScalar();
            if (id == null)
                return null;

            return GetQuestionById(Convert.ToInt32(id));
        }

        public List<Question> GetAllQuestions()
        {
            using var con = _context.CreateConnection();
            using var cmd = con.CreateCommand();

            cmd.CommandText = "SELECT Id FROM Questions";

            using var reader = cmd.ExecuteReader();
            var result = new List<Question>();

            while (reader.Read())
            {
                var q = GetQuestionById(reader.GetInt32(0));
                if (q != null)
                    result.Add(q);
            }

            return result;
        }

        public void UpdateQuestion(Question question)
        {
            using var con = _context.CreateConnection();
            using var tx = con.BeginTransaction();

            using var idCmd = con.CreateCommand();
            idCmd.CommandText =
                "SELECT Id FROM Questions WHERE Title = @title";
            idCmd.Parameters.AddWithValue("@title", question.Title);

            var idObj = idCmd.ExecuteScalar();
            if (idObj == null)
                throw new InvalidOperationException("Question not found");

            var id = Convert.ToInt32(idObj);

            using var qCmd = con.CreateCommand();
            qCmd.CommandText =
                """
            UPDATE Questions
            SET Category = @category,
                Type = @type
            WHERE Id = @id
            """;

            qCmd.Parameters.AddWithValue("@id", id);
            qCmd.Parameters.AddWithValue("@category", (int)question.QuizCategory);
            qCmd.Parameters.AddWithValue(
                "@type",
                question is MultipleAnswerQuestion ? 1 : 0
            );

            qCmd.ExecuteNonQuery();

            using var delCmd = con.CreateCommand();
            delCmd.CommandText =
                "DELETE FROM Answers WHERE QuestionId = @id";
            delCmd.Parameters.AddWithValue("@id", id);
            delCmd.ExecuteNonQuery();

            for (int i = 0; i < question.Answers.Count; i++)
            {
                using var aCmd = con.CreateCommand();
                aCmd.CommandText =
                    """
                INSERT INTO Answers (QuestionId, Text, IsCorrect)
                VALUES (@qid, @text, @correct)
                """;

                aCmd.Parameters.AddWithValue("@qid", id);
                aCmd.Parameters.AddWithValue("@text", question.Answers[i]);
                aCmd.Parameters.AddWithValue(
                    "@correct",
                    question.IsCorrect(new List<int> { i }) ? 1 : 0
                );

                aCmd.ExecuteNonQuery();
            }

            tx.Commit();
        }

        public void DeleteQuestion(int id)
        {
            using var con = _context.CreateConnection();
            using var tx = con.BeginTransaction();

            using var aCmd = con.CreateCommand();
            aCmd.CommandText =
                "DELETE FROM Answers WHERE QuestionId = @id";
            aCmd.Parameters.AddWithValue("@id", id);
            aCmd.ExecuteNonQuery();

            using var qCmd = con.CreateCommand();
            qCmd.CommandText =
                "DELETE FROM Questions WHERE Id = @id";
            qCmd.Parameters.AddWithValue("@id", id);
            qCmd.ExecuteNonQuery();

            tx.Commit();
        }
    }
}
