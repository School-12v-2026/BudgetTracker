using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalBudgetTracker.Services
{
    internal class LoginService
    {
        public string Login()
        {
            Console.Clear();
            Console.WriteLine("=== LOGIN ===");
            Console.Write("Въведи потребителско име: ");

            string username = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(username))
            {
                Console.Write("Невалидно име. Опитай пак: ");
                username = Console.ReadLine();
            }

            return username.Trim();
        }
    }
}
