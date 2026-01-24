using QuizApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Domain.Entities
{
    public class User
    {
        public string Login { get; private init; } = null!;
        public string PasswordHash { get; private set; } = null!;
        public DateTime BirthDate { get; private set; }
        public Role Role { get; private set; }

        // if User Role is Admin
        public bool IsAdmin => Role == Role.Admin;

        public User(string login, string passwordHash, DateTime birthDate, Role role)
        {
            Login = login;
            PasswordHash = passwordHash;
            BirthDate = birthDate;
            Role = role;
        }

        public void ChangePassword(string newPasswordHash)
        {
            PasswordHash = newPasswordHash;
        }

        public void ChangeBirthDate(DateTime newBirthDate)
        {
            BirthDate = newBirthDate;
        }

        public void ChangeRole(Role role)
        {
            Role = role;
        }

        public override string ToString()
        {
            return $"--- {Role} --- \n" +
                $"Login: {Login}\n" +
                $"Date of birth: {BirthDate:dd/MM/yyyy}";
        }
    }
}
