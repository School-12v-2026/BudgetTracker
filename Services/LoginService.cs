using System;

namespace PersonalBudgetTracker.Services
{
    public class LoginService
    {
        public string Login()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("════════ LOGIN ════════");
            Console.ResetColor();

            string username;
            do
            {
                Console.Write("Потребителско име: ");
                username = Console.ReadLine();
            }
            while (string.IsNullOrWhiteSpace(username));

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Добре дошъл, {username}!");
            Console.ResetColor();

            return username;
        }
    }
}