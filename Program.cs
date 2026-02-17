using System;
using System.Collections.Generic;
using System.IO;

namespace PersonalBudgetTracker
{
    internal class Program
    {
        private static ExpenseManager expenseManager = new ExpenseManager();
        private static FileService fileService;
        private static SortingService sortingService = new SortingService();
        private static StatisticsService statisticsService = new StatisticsService();

        static void Main(string[] args)
        {
            Console.Title = "💰 Personal Budget Tracker";

            // ===== LOGIN =====
            LoginService loginService = new LoginService();
            string username = loginService.Login();

            // ===== FILE SERVICE С USER =====
            fileService = new FileService(username);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║               💰 PERSONAL BUDGET TRACKER 💰              ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"\n Потребител: {username}");
            Console.ResetColor();

            // Зареждане на данни от файл
            LoadExpensesFromFile();

            bool exit = false;
            while (!exit)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n" + new string('═', 50));
                Console.ResetColor();

                DisplayMenu();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("\n Изберете опция: ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                string choice = Console.ReadLine();
                Console.ResetColor();

                switch (choice)
                {
                    case "1":
                        AddNewExpense();
                        SaveExpensesToFile();
                        break;
                    case "2":
                        ViewAllExpenses();
                        break;
                    case "3":
                        if (DeleteExpense())
                            SaveExpensesToFile();
                        break;
                    case "4":
                        SortExpenses();
                        break;
                    case "5":
                        ShowStatistics();
                        break;
                    case "6":
                        SaveExpensesToFile();
                        break;
                    case "7":
                        SaveExpensesToFile();
                        exit = true;
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\n Данните са запазени. Благодарим, че използвахте приложението!");
                        Console.ResetColor();
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n Невалиден избор! Моля, опитайте отново.");
                        Console.ResetColor();
                        break;
                }

                if (!exit)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\nНатиснете Enter за да продължите...");
                    Console.ResetColor();
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }

        static void DisplayMenu()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n ГЛАВНО МЕНЮ");
            Console.WriteLine(new string('─', 30));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" 1. Добави нов разход");
            Console.WriteLine(" 2. Преглед на всички разходи");
            Console.WriteLine(" 3. Изтрий разход");
            Console.WriteLine(" 4. Сортирай разходи");
            Console.WriteLine(" 5. Статистика");
            Console.WriteLine(" 6. Запази данни във файл");
            Console.WriteLine(" 7. Изход");
            Console.ResetColor();
        }

        static void AddNewExpense()
        {
            try
            {
                Console.Write(" Въведете сума: ");
                decimal amount = decimal.Parse(Console.ReadLine());

                Console.Write(" Въведете категория: ");
                string category = Console.ReadLine();

                Console.Write(" Въведете дата (yyyy-MM-dd) или Enter за днес: ");
                string dateInput = Console.ReadLine();

                DateTime date = string.IsNullOrEmpty(dateInput)
                    ? DateTime.Today
                    : DateTime.Parse(dateInput);

                expenseManager.AddExpense(amount, category, date);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(" Разходът е добавен успешно.");
                Console.ResetColor();
            }
            catch
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" Грешка при въвеждане на данните.");
                Console.ResetColor();
            }
        }

        static void ViewAllExpenses()
        {
            var expenses = expenseManager.GetAll();

            if (expenses.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(" Няма разходи.");
                Console.ResetColor();
                return;
            }

            foreach (var e in expenses)
            {
                Console.WriteLine($"{e.Id}. {e.Date:yyyy-MM-dd} | {e.Category} | {e.Amount:C2}");
            }
        }

        static bool DeleteExpense()
        {
            Console.Write(" Въведете ID за изтриване: ");
            int id = int.Parse(Console.ReadLine());
            return expenseManager.DeleteExpense(id);
        }

        static void SortExpenses()
        {
            Console.WriteLine(" 1. По сума");
            Console.WriteLine(" 2. По дата");
            Console.WriteLine(" 3. По категория");

            string choice = Console.ReadLine();
            List<Expense> sorted = null;

            if (choice == "1")
                sorted = sortingService.SortByAmount(expenseManager.GetAll());
            else if (choice == "2")
                sorted = sortingService.SortByDate(expenseManager.GetAll());
            else if (choice == "3")
                sorted = sortingService.SortByCategory(expenseManager.GetAll());

            if (sorted != null)
            {
                foreach (var e in sorted)
                    Console.WriteLine($"{e.Id}. {e.Date:yyyy-MM-dd} | {e.Category} | {e.Amount:C2}");
            }
        }

        static void ShowStatistics()
        {
            var expenses = expenseManager.GetAll();

            if (expenses.Count == 0)
            {
                Console.WriteLine(" Няма данни за статистика.");
                return;
            }

            Console.WriteLine($" Общо: {statisticsService.GetTotal(expenses):C2}");
            Console.WriteLine($" Средно: {statisticsService.GetAverage(expenses):C2}");

            var max = statisticsService.GetMaxExpense(expenses);
            if (max != null)
                Console.WriteLine($" Най-голям разход: {max.Amount:C2} ({max.Category})");
        }

        static void LoadExpensesFromFile()
        {
            var loaded = fileService.Load();
            expenseManager.SetExpenses(loaded);
        }

        static void SaveExpensesToFile()
        {
            fileService.Save(expenseManager.GetAll());
        }
    }
}