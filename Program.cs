using PersonalBudgetTracker.Models;
using PersonalBudgetTracker.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

            LoginService loginService = new LoginService();
            string username = loginService.Login();

            fileService = new FileService(username);


        private static FileService fileService = new FileService();
        private static SortingService sortingService = new SortingService();
        private static StatisticsService statisticsService = new StatisticsService();
        static void Main(string[] args)
        {
            Console.Title = "💰 Personal Budget Tracker";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║               💰 PERSONAL BUDGET TRACKER 💰              ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"\n Потребител: {username}");
            Console.ResetColor();

            // Зареждане на данни от файл
            // Показване пътя на файла ПРЕДИ зареждането
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"\n Файл: {Path.GetFullPath("expenses.txt")}");
            Console.ResetColor();

            // Зареждане на данни от файл при стартиране
            LoadExpensesFromFile();

            expenseManager.SetExpenses(fileService.Load());


            bool exit = false;
            while (!exit)
            {
                DisplayMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddNewExpense();
                        fileService.Save(expenseManager.GetAll());
                        break;
                    case "2":
                        ViewAllExpenses();
                        break;
                    case "3":
                        if (DeleteExpense())

                            SaveExpensesToFile();
                        {
                            SaveExpensesToFile();
                        }

                            fileService.Save(expenseManager.GetAll());

                        break;
                    case "4":
                        SortExpenses();
                        break;
                    case "5":
                        ShowStatistics();
                        break;
                    case "6":
                        fileService.Save(expenseManager.GetAll());
                        break;
                    case "7":
                        fileService.Save(expenseManager.GetAll());
                        exit = true;
                        break;
                }


                if (!exit)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\nНатиснете Enter за да продължите...");
                    Console.ResetColor();
                    Console.ReadLine();
                    Console.Clear();
                    Console.WriteLine("\n" + new string('─', 40));
                    Console.Write("Натиснете ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("Enter");
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine(" за да продължите...");
                    Console.ResetColor();
                    Console.ReadLine();
                    Console.Clear();

                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("\n PERSONAL BUDGET TRACKER");
                    Console.WriteLine(new string('═', 30));
                    Console.ResetColor();
                }

                Console.WriteLine("\nEnter за продължаване...");
                Console.ReadLine();
                Console.Clear();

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
            Console.WriteLine(" 1.  Добави нов разход");
            Console.WriteLine(" 2.  Преглед на всички разходи");
            Console.WriteLine(" 3.  Изтрий разход");
            Console.WriteLine(" 4.  Сортирай разходи");
            Console.WriteLine(" 5.  Статистика");
            Console.WriteLine(" 6.  Запази данни във файл");
            Console.WriteLine(" 7.  Изход (автоматично запазва)");
            Console.ResetColor();

            Console.WriteLine("\n1. Добави разход");
            Console.WriteLine("2. Всички разходи");
            Console.WriteLine("3. Изтрий разход");
            Console.WriteLine("4. Сортиране");
            Console.WriteLine("5. Статистика");
            Console.WriteLine("6. Запази");
            Console.WriteLine("7. Изход");
            Console.Write("Избор: ");

        }

        static void AddNewExpense()
        {
            Console.Write("Сума: ");
            decimal amount = decimal.Parse(Console.ReadLine());

            Console.Write("Категория: ");
            string category = Console.ReadLine();

            Console.Write("Дата (yyyy-MM-dd или Enter): ");
            string input = Console.ReadLine();
            DateTime date = string.IsNullOrEmpty(input) ? DateTime.Today : DateTime.Parse(input);


                DateTime date = string.IsNullOrEmpty(dateInput)
                    ? DateTime.Today
                    : DateTime.Parse(dateInput);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n" + new string('─', 30));
            Console.WriteLine("➕ ДОБАВЯНЕ НА РАЗХОД");
            Console.WriteLine(new string('─', 30));
            Console.ResetColor();

            try
            {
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

                expenseManager.AddExpense(amount, category, date);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(" Разходът е добавен успешно.");
                Console.ResetColor();
            }
            catch
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" Грешка при въвеждане на данните.");
                Console.WriteLine($"\n Разходът беше добавен успешно с ID: {expenseManager.GetAll().Count}");
                Console.ResetColor();
            }
            catch (FormatException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n Грешен формат на данните! Моля, опитайте отново.");
                Console.ResetColor();
            }

            expenseManager.AddExpense(amount, category, date);

        }

        static void ViewAllExpenses()
        {

            var expenses = expenseManager.GetAll();

            if (expenses.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(" Няма разходи.");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n" + new string('═', 60));
            Console.WriteLine("  ВСИЧКИ РАЗХОДИ");
            Console.WriteLine(new string('═', 60));
            Console.ResetColor();

            if (expenses.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n Няма записани разходи.");
                Console.ResetColor();
                return;
            }

            foreach (var e in expenses)
            {
                Console.WriteLine($"{e.Id}. {e.Date:yyyy-MM-dd} | {e.Category} | {e.Amount:C2}");
            }
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"{"ID",-5} {"Дата",-15} {"Категория",-20} {"Сума",-10}");
            Console.WriteLine(new string('─', 60));
            Console.ResetColor();

            decimal total = 0;
            foreach (var expense in expenses)
            {
                if (expense.Amount < 0)
                    Console.ForegroundColor = ConsoleColor.Red;
                else
                    Console.ForegroundColor = ConsoleColor.White;

                Console.WriteLine($"{expense.Id,-5} {expense.Date:yyyy-MM-dd,-15} {expense.Category,-20} {expense.Amount,-10:C2}");
                total += expense.Amount;
            }

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(new string('─', 60));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($" Общ брой разходи: {expenses.Count}");
            Console.WriteLine($" Обща сума: {total:C2}");
            Console.ResetColor();

            foreach (var e in expenseManager.GetAll())
                Console.WriteLine($"{e.Id}. {e.Date:yyyy-MM-dd} | {e.Category} | {e.Amount:F2}");

        }

        static bool DeleteExpense()
        {
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());
            return expenseManager.DeleteExpense(id);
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
            Console.WriteLine("1. По сума");
            Console.WriteLine("2. По дата");
            Console.WriteLine("3. По категория");

            string choice = Console.ReadLine();
            List<Expense> sorted = null;

            if (choice == "1")
                sorted = sortingService.SortByAmount(expenseManager.GetAll());
            else if (choice == "2")
                sorted = sortingService.SortByDate(expenseManager.GetAll());
            else if (choice == "3")
                sorted = sortingService.SortByCategory(expenseManager.GetAll());

            if (sorted != null)
                foreach (var e in sorted)

                    Console.WriteLine($"{e.Id}. {e.Date:yyyy-MM-dd} | {e.Category} | {e.Amount:C2}");
            }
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
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(" Невалиден избор.");
                    Console.ResetColor();
                    return;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(sortType);
            Console.WriteLine(new string('─', 60));
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"{"ID",-5} {"Дата",-15} {"Категория",-20} {"Сума",-10}");
            Console.WriteLine(new string('─', 60));
            Console.ResetColor();

            foreach (var expense in sortedExpenses)
            {
                Console.WriteLine($"{expense.Id,-5} {expense.Date:yyyy-MM-dd,-15} {expense.Category,-20} {expense.Amount,-10:C2}");
            }

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(new string('─', 60));
            Console.ResetColor();

                    Console.WriteLine($"{e.Id}. {e.Date:yyyy-MM-dd} | {e.Category} | {e.Amount:F2}");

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

            Console.ForegroundColor = ConsoleColor.Magenta;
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
            var loaded = fileService.Load();
            expenseManager.SetExpenses(loaded);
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
            fileService.Save(expenseManager.GetAll());

            Console.WriteLine($"Общо: {statisticsService.GetTotal(expenses):F2}");
            Console.WriteLine($"Средно: {statisticsService.GetAverage(expenses):F2}");

        }
    }
}
            try
            {
                fileService.Save(expenseManager.GetAll());

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n Файлът е запазен успешно!");
                Console.WriteLine($" Местоположение: {Path.GetFullPath("expenses.txt")}");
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
