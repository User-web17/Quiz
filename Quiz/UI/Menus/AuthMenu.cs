using QuizApp.Application.Services;
using QuizApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.UI.Menus
{
    public class AuthMenu
    {
        private readonly AuthService _auth;

        public AuthMenu(AuthService auth)
        {
            _auth = auth;
        }

        public User Show()
        {
            while (true)
            {
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Register");
                Console.Write("Choice: ");

                var choice = Console.ReadLine();

                try
                {
                    if (choice == "1")
                    {
                        Console.Write("Login: ");
                        var login = Console.ReadLine()!;
                        Console.Write("Password: ");
                        var pass = Console.ReadLine()!;
                        return _auth.Login(login, pass);
                    }

                    if (choice == "2")
                    {
                        Console.Write("Login: ");
                        var login = Console.ReadLine()!;
                        Console.Write("Password: ");
                        var pass = Console.ReadLine()!;
                        Console.Write("Birth date (yyyy-mm-dd): ");
                        var date = DateTime.Parse(Console.ReadLine()!);

                        return _auth.Register(login, pass, date);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }

}
