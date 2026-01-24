using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Infrastructure.SQLite
{
    public class SQLiteDBContext
    {
        private readonly string _connectionString;

        public SQLiteDBContext(string dbPath)
        {
            _connectionString = $"Data Source={dbPath}";
            Initialize();
        }

        public SqliteConnection CreateConnection()
        {
            var connection = new SqliteConnection(_connectionString);
            connection.Open();
            return connection;
        }

        private void Initialize()
        {
            using var connection = CreateConnection();
            using var command = connection.CreateCommand();

            command.CommandText =
            """
            CREATE TABLE IF NOT EXISTS Users (
                Login TEXT PRIMARY KEY,
                PasswordHash TEXT NOT NULL,
                BirthDate TEXT NOT NULL,
                Role INTEGER NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Questions (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                Category INTEGER NOT NULL,
                Type INTEGER NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Answers (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                QuestionId INTEGER NOT NULL,
                Text TEXT NOT NULL,
                IsCorrect INTEGER NOT NULL,
                FOREIGN KEY (QuestionId) REFERENCES Questions(Id)
            );

            CREATE TABLE IF NOT EXISTS QuizResults (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                UserLogin TEXT NOT NULL,
                Category INTEGER NOT NULL,
                Score INTEGER NOT NULL,
                CompletionTimeSeconds INTEGER NOT NULL,
                CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (UserLogin) REFERENCES Users(Login)
            );
            """;

            command.ExecuteNonQuery();
        }
    }
}
