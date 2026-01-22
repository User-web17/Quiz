using QuizApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Domain.Interfaces
{
    public interface IUserRepository
    {
        User? GetUserByLogin(string userLogin);
        bool IsLoginExist(string userLogin);
        void CreateUser(User user);
        void UpdateUser(User user);
    }
}
