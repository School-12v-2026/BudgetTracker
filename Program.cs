using PersonalBudgetTracker.Models;
using PersonalBudgetTracker.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PersonalBudgetTracker
{
    internal class Program
    {
        private static ExpenseManager expenseManager = new ExpenseManager();
        private static FileService fileService;
        private static SortingService sortingService = new SortingService();
        private static StatisticsService statisticsService = new StatisticsService();
        private static SearchService searchService = new SearchService(); // Ново
        private static string username;

        static void Main(string[] args)
        {
            Console.Title = "💰 Personal Budget Tracker";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                PERSONAL BUDGET TRACKER                   ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
            Console.ResetColor();

            // Login
            LoginService loginService = new LoginService();
            username = loginService.Login();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"\n Потребител: {username}");
            Console.ResetColor();

            // Initialize FileService with username
            fileService = new FileService(username);

            // Show file path
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"\n Файл: {Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName, $"expenses_{username}.txt")}");
            Console.ResetColor();

            // Load data from file
            LoadExpensesFromFile();

            bool exit = false;
            while (!exit)
            {
                DisplayMenu();
                string choice = Console.ReadLine();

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
                        {
                            SaveExpensesToFile();
                        }
                        break;
                    case "4":
                        SortExpenses();
                        break;
                    case "5":
                        SearchExpenses();  // Ново - търсене
                        break;
                    case "6":
                        ShowStatistics();
                        break;
                    case "7":
                        SaveExpensesToFile();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\n Данните са запазени успешно!");
                        Console.ResetColor();
                        break;
                    case "8":
                        SaveExpensesToFile();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\n Данните са запазени. До скоро!");
                        Console.ResetColor();
                        exit = true;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n Невалиден избор. Моля, опитайте отново.");
                        Console.ResetColor();
                        break;
                }

                if (!exit)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\n Натиснете Enter за да продължите...");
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
            Console.WriteLine(" 5. Търсене");  // Ново
            Console.WriteLine(" 6. Статистика");
            Console.WriteLine(" 7. Запази данни във файл");
            Console.WriteLine(" 8. Изход");
            Console.ResetColor();

            Console.Write("\n Избор: ");
        }

        static void AddNewExpense()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n" + new string('─', 30));
            Console.WriteLine("➕ ДОБАВЯНЕ НА РАЗХОД");
            Console.WriteLine(new string('─', 30));
            Console.ResetColor();

            try
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write(" Въведете име на разхода: ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                string name = Console.ReadLine();
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.White;
                Console.Write(" Въведете сума: ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                decimal amount = decimal.Parse(Console.ReadLine());
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.White;
                Console.Write(" Въведете категория: ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                string category = Console.ReadLine();
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.White;
                Console.Write(" Въведете статус (Planned/Paid/Cancelled) [Enter за Planned]: ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                string status = Console.ReadLine();
                Console.ResetColor();

                if (string.IsNullOrWhiteSpace(status))
                    status = "Planned";

                Console.ForegroundColor = ConsoleColor.White;
                Console.Write(" Въведете дата (yyyy-MM-dd) или натиснете Enter за днешна дата: ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                string dateInput = Console.ReadLine();
                Console.ResetColor();

                DateTime date;
                if (string.IsNullOrEmpty(dateInput))
                {
                    date = DateTime.Today;
                }
                else
                {
                    date = DateTime.Parse(dateInput);
                }

                expenseManager.AddExpense(amount, category, date, name, status);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n Разходът е добавен успешно.");
                Console.ResetColor();
            }
            catch (FormatException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n Грешен формат на данните! Моля, опитайте отново.");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n Грешка при въвеждане на данните: {ex.Message}");
                Console.ResetColor();
            }
        }

        static void ViewAllExpenses()
        {
            var expenses = expenseManager.GetAll();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n" + new string('═', 80));
            Console.WriteLine("  ВСИЧКИ РАЗХОДИ");
            Console.WriteLine(new string('═', 80));
            Console.ResetColor();

            if (expenses.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n Няма записани разходи.");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"{"ID",-5} {"Име",-20} {"Дата",-12} {"Категория",-15} {"Статус",-12} {"Сума",-10}");
            Console.WriteLine(new string('─', 80));
            Console.ResetColor();

            decimal total = 0;
            foreach (var expense in expenses)
            {
                // Цвят според статуса
                switch (expense.Status?.ToLower())
                {
                    case "planned":
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        break;
                    case "paid":
                        Console.ForegroundColor = ConsoleColor.Green;
                        break;
                    case "cancelled":
                        Console.ForegroundColor = ConsoleColor.Red;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                }

                Console.WriteLine($"{expense.Id,-5} {Truncate(expense.Name, 18),-20} {expense.Date:yyyy-MM-dd,-12} {Truncate(expense.Category, 13),-15} {expense.Status,-12} {expense.Amount,-10:C2}");
                total += expense.Amount;
            }

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(new string('─', 80));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($" Общ брой разходи: {expenses.Count}");
            Console.WriteLine($" Обща сума: {total:C2}");
            Console.ResetColor();
        }

        // Помощен метод за скъсяване на дълъг текст
        static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength - 3) + "...";
        }

        static bool DeleteExpense()
        {
            ViewAllExpenses();

            if (expenseManager.GetAll().Count == 0)
                return false;

            try
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n" + new string('─', 30));
                Console.WriteLine(" ИЗТРИВАНЕ НА РАЗХОД");
                Console.WriteLine(new string('─', 30));
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.White;
                Console.Write(" Въведете ID на разход за изтриване: ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                int id = int.Parse(Console.ReadLine());
                Console.ResetColor();

                bool success = expenseManager.DeleteExpense(id);
                if (success)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n Разходът с ID {id} беше изтрит успешно.");
                    Console.ResetColor();
                    return true;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n Разход с ID {id} не беше намерен.");
                    Console.ResetColor();
                    return false;
                }
            }
            catch (FormatException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n Моля, въведете валидно число за ID.");
                Console.ResetColor();
                return false;
            }
        }

        static void SortExpenses()
        {
            if (expenseManager.GetAll().Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n Няма разходи за сортиране.");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n" + new string('─', 30));
            Console.WriteLine(" СОРТИРАНЕ НА РАЗХОДИ");
            Console.WriteLine(new string('─', 30));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(" 1. По сума (възходящо)");
            Console.WriteLine(" 2. По дата (възходящо)");
            Console.WriteLine(" 3. По категория (азбучно)");
            Console.WriteLine(" 4. По име (азбучно)"); // Ново
            Console.WriteLine(" 5. По статус"); // Ново
            Console.WriteLine(new string('─', 30));
            Console.ResetColor();

            Console.Write(" Изберете начин на сортиране: ");
            string choice = Console.ReadLine();
            Console.WriteLine();

            List<Expense> sortedExpenses = null;
            string sortType = "";

            switch (choice)
            {
                case "1":
                    sortedExpenses = sortingService.SortByAmount(expenseManager.GetAll());
                    sortType = " Сортирано по сума:";
                    break;
                case "2":
                    sortedExpenses = sortingService.SortByDate(expenseManager.GetAll());
                    sortType = " Сортирано по дата:";
                    break;
                case "3":
                    sortedExpenses = sortingService.SortByCategory(expenseManager.GetAll());
                    sortType = " Сортирано по категория:";
                    break;
                case "4":
                    sortedExpenses = expenseManager.GetAll().OrderBy(e => e.Name).ToList();
                    sortType = " Сортирано по име:";
                    break;
                case "5":
                    sortedExpenses = expenseManager.GetAll().OrderBy(e => e.Status).ToList();
                    sortType = " Сортирано по статус:";
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(" Невалиден избор.");
                    Console.ResetColor();
                    return;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(sortType);
            Console.WriteLine(new string('─', 80));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"{"ID",-5} {"Име",-20} {"Дата",-12} {"Категория",-15} {"Статус",-12} {"Сума",-10}");
            Console.WriteLine(new string('─', 80));
            Console.ResetColor();

            foreach (var expense in sortedExpenses)
            {
                Console.WriteLine($"{expense.Id,-5} {Truncate(expense.Name, 18),-20} {expense.Date:yyyy-MM-dd,-12} {Truncate(expense.Category, 13),-15} {expense.Status,-12} {expense.Amount,-10:C2}");
            }

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(new string('─', 80));
            Console.ResetColor();
        }

        // НОВ МЕТОД - Търсене на разходи
        static void SearchExpenses()
        {
            var expenses = expenseManager.GetAll();

            if (expenses.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n Няма разходи за търсене.");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n" + new string('═', 50));
            Console.WriteLine(" ТЪРСЕНЕ НА РАЗХОДИ");
            Console.WriteLine(new string('═', 50));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(" 1. Търсене по име");
            Console.WriteLine(" 2. Търсене по статус");
            Console.WriteLine(" 3. Комбинирано търсене (име + статус)");
            Console.WriteLine(" 4. Покажи всички статуси");
            Console.WriteLine(new string('─', 30));
            Console.ResetColor();

            Console.Write(" Изберете вид търсене: ");
            string choice = Console.ReadLine();
            Console.WriteLine();

            List<Expense> results = new List<Expense>();

            switch (choice)
            {
                case "1": // Търсене по име
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(" Въведете име за търсене: ");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    string searchName = Console.ReadLine();
                    Console.ResetColor();

                    results = searchService.SearchByName(expenses, searchName);
                    DisplaySearchResults(results, $"Резултати от търсене по име: \"{searchName}\"");
                    break;

                case "2": // Търсене по статус
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(" Въведете статус (Planned/Paid/Cancelled): ");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    string searchStatus = Console.ReadLine();
                    Console.ResetColor();

                    results = searchService.SearchByStatus(expenses, searchStatus);
                    DisplaySearchResults(results, $"Резултати от търсене по статус: \"{searchStatus}\"");
                    break;

                case "3": // Комбинирано търсене
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(" Въведете име (или Enter за пропускане): ");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    string nameFilter = Console.ReadLine();
                    Console.ResetColor();

                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(" Въведете статус (или Enter за пропускане): ");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    string statusFilter = Console.ReadLine();
                    Console.ResetColor();

                    results = searchService.SearchByNameAndStatus(expenses, nameFilter, statusFilter);
                    DisplaySearchResults(results, "Резултати от комбинирано търсене:");
                    break;

                case "4": // Покажи всички статуси
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n Валидни статуси:");
                    foreach (var status in searchService.GetValidStatuses())
                    {
                        Console.WriteLine($" • {status}");
                    }
                    Console.ResetColor();
                    break;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(" Невалиден избор.");
                    Console.ResetColor();
                    break;
            }
        }

        // Помощен метод за визуализиране на резултатите от търсенето
        static void DisplaySearchResults(List<Expense> results, string title)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n{title}");
            Console.WriteLine(new string('─', 80));
            Console.ResetColor();

            if (results.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(" Няма намерени резултати.");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"{"ID",-5} {"Име",-20} {"Дата",-12} {"Категория",-15} {"Статус",-12} {"Сума",-10}");
            Console.WriteLine(new string('─', 80));
            Console.ResetColor();

            decimal total = 0;
            foreach (var expense in results)
            {
                // Цвят според статуса
                switch (expense.Status?.ToLower())
                {
                    case "planned":
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        break;
                    case "paid":
                        Console.ForegroundColor = ConsoleColor.Green;
                        break;
                    case "cancelled":
                        Console.ForegroundColor = ConsoleColor.Red;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                }

                Console.WriteLine($"{expense.Id,-5} {Truncate(expense.Name, 18),-20} {expense.Date:yyyy-MM-dd,-12} {Truncate(expense.Category, 13),-15} {expense.Status,-12} {expense.Amount,-10:C2}");
                total += expense.Amount;
            }

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(new string('─', 80));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($" Намерени: {results.Count} разхода");
            Console.WriteLine($" Обща сума: {total:C2}");
            Console.ResetColor();
        }

        static void ShowStatistics()
        {
            var expenses = expenseManager.GetAll();

            if (expenses.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n Няма разходи за статистика.");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n" + new string('═', 50));
            Console.WriteLine(" СТАТИСТИКА");
            Console.WriteLine(new string('═', 50));
            Console.ResetColor();

            decimal total = statisticsService.GetTotal(expenses);
            decimal average = statisticsService.GetAverage(expenses);
            var maxExpense = statisticsService.GetMaxExpense(expenses);
            var byCategory = statisticsService.GetByCategory(expenses);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n Обща сума на разходите: {total:C2}");
            Console.WriteLine($" Средна стойност на разход: {average:C2}");
            Console.ResetColor();

            if (maxExpense != null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($" Най-голям разход: {maxExpense.Amount:C2} ({maxExpense.Category} на {maxExpense.Date:yyyy-MM-dd})");
                Console.ResetColor();
            }

            // Статистика по статус (НОВО)
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n Разходи по статус:");
            Console.WriteLine(new string('─', 35));

            var byStatus = expenses
                .GroupBy(e => e.Status ?? "Unknown")
                .ToDictionary(g => g.Key, g => new { Count = g.Count(), Total = g.Sum(e => e.Amount) });

            foreach (var status in byStatus)
            {
                Console.WriteLine($" {status.Key,-12}: {status.Value.Count} бр. / {status.Value.Total,10:C2}");
            }
            Console.WriteLine(new string('─', 35));

            Console.WriteLine("\n Разходи по категории:");
            Console.WriteLine(new string('─', 35));
            Console.WriteLine($"{"Категория",-20} {"Обща сума",-15}");
            Console.WriteLine(new string('─', 35));
            Console.ResetColor();

            foreach (var category in byCategory)
            {
                Console.WriteLine($"{category.Key,-20} {category.Value,-15:C2}");
            }

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(new string('─', 35));
            Console.ResetColor();
        }

        static void LoadExpensesFromFile()
        {
            try
            {
                var loadedExpenses = fileService.Load();
                expenseManager.SetExpenses(loadedExpenses);

                if (loadedExpenses.Count > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n Заредени са {loadedExpenses.Count} разходи от файл.\n");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\n Няма запазени разходи. Започнете с добавяне на нов разход!\n");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n Грешка при зареждане от файл: {ex.Message}");
                Console.WriteLine(" Ще бъде създаден нов празен списък.\n");
                Console.ResetColor();
            }
        }

        static void SaveExpensesToFile()
        {
            try
            {
                fileService.Save(expenseManager.GetAll());

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n Файлът е запазен успешно!");
                Console.WriteLine($" Местоположение: {Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName, $"expenses_{username}.txt")}");
                Console.WriteLine($" Брой записи: {expenseManager.GetAll().Count}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n Грешка при запис във файл: {ex.Message}");
                Console.ResetColor();
            }
        }
    }
}