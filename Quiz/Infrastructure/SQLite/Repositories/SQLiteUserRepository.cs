using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;
using QuizApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Infrastructure.SQLite.Repositories
{
    public class SQLiteUserRepository : IUserRepository
    {
        private readonly SQLiteDBContext _context;

        public SQLiteUserRepository(SQLiteDBContext context)
        {
            _context = context;
        }

        public bool IsLoginExist(string userLogin)
        {
            using var con = _context.CreateConnection();
            using var cmd = con.CreateCommand();

            cmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Login = @login";
            cmd.Parameters.AddWithValue("@login", userLogin);

            return (long)cmd.ExecuteScalar()! > 0;
        }

        public User? GetUserByLogin(string userLogin)
        {
            using var con = _context.CreateConnection();
            using var cmd = con.CreateCommand();

            cmd.CommandText =
                "SELECT Login, PasswordHash, BirthDate, Role FROM Users WHERE Login = @login";
            cmd.Parameters.AddWithValue("@login", userLogin);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new User(
                reader.GetString(0),
                reader.GetString(1),
                DateTime.Parse(reader.GetString(2)),
                (Role)reader.GetInt32(3)
            );
        }

        public void CreateUser(User user)
        {
            using var con = _context.CreateConnection();
            using var cmd = con.CreateCommand();

            cmd.CommandText =
                """
                INSERT INTO Users (Login, PasswordHash, BirthDate, Role)
                VALUES (@login, @hash, @birth, @role)
                """;

            cmd.Parameters.AddWithValue("@login", user.Login);
            cmd.Parameters.AddWithValue("@hash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@birth", user.BirthDate.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@role", (int)user.Role);

            cmd.ExecuteNonQuery();
        }

        public void UpdateUser(User user)
        {
            using var con = _context.CreateConnection();
            using var cmd = con.CreateCommand();

            cmd.CommandText =
                """
                UPDATE Users
                SET PasswordHash = @hash,
                    BirthDate = @birth,
                    Role = @role
                WHERE Login = @login
                """;

            cmd.Parameters.AddWithValue("@login", user.Login);
            cmd.Parameters.AddWithValue("@hash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@birth", user.BirthDate.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@role", (int)user.Role);

            cmd.ExecuteNonQuery();
        }
    }
}
