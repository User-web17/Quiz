using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;
using QuizApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace QuizApp.Application.Services
{
    public class AuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // ?? - if left = null use right

        public User Login(string login, string password)
        {
            var user = _userRepository.GetUserByLogin(login)
                ?? throw new Exception("User not found");

            if (user.PasswordHash != HashPassword(password))
                throw new Exception("Invalid password");

            return user;
        }

        public User Register(string login, string password, DateTime birthDate, Role role = Role.User)
        {
            if (_userRepository.IsLoginExist(login))
                throw new Exception("Login already exists");

            var user = new User(
                login,
                HashPassword(password),
                birthDate,
                role
            );

            _userRepository.CreateUser(user);
            return user;
        }

        public void ChangePassword(User user, string oldPassword, string newPassword)
        {
            if (user.PasswordHash != HashPassword(oldPassword))
                throw new Exception("Old password is incorrect");

            user.ChangePassword(HashPassword(newPassword));
            _userRepository.UpdateUser(user);
        }

        public void ChangeBirthDate(User user, DateTime newBirthDate)
        {
            user.ChangeBirthDate(newBirthDate);
            _userRepository.UpdateUser(user);
        }

        // Hashing password with System.Security.Cryptography.SHA256
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }
    }
}
