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
        private static FileService fileService = new FileService();
        private static SortingService sortingService = new SortingService();
        private static StatisticsService statisticsService = new StatisticsService();
        static void Main(string[] args)
        {
            Console.WriteLine("Добре дошли в Personal Budget Tracker!");
            Console.WriteLine("======================================\n");

            // Показване пътя на файла ПРЕДИ зареждането
            Console.WriteLine($"Търсене на файл в: {Path.GetFullPath("expenses.txt")}");
           // Console.WriteLine($"Файлът съществува ли: {File.Exists("expenses.txt")}\n");

            // Зареждане на данни от файл при стартиране
            LoadExpensesFromFile();

            bool exit = false;
            while (!exit)
            {
                DisplayMenu();
                Console.Write("Изберете опция: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddNewExpense();
                        SaveExpensesToFile(); // Запазване веднага след добавяне
                        break;
                    case "2":
                        ViewAllExpenses();
                        break;
                    case "3":
                        if (DeleteExpense())
                        {
                            SaveExpensesToFile(); // Запазване след изтриване
                        }
                        break;
                    case "4":
                        SortExpenses();
                        break;
                    case "5":
                        ShowStatistics();
                        break;
                    case "6":
                        SaveExpensesToFile(); // Ръчно запазване
                        break;
                    case "7":
                        // Автоматично запазване при изход
                        SaveExpensesToFile();
                        exit = true;
                        Console.WriteLine("Данните са запазени. Благодарим, че използвахте приложението!");
                        break;
                    default:
                        Console.WriteLine("Невалиден избор! Моля, опитайте отново.");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine();
                    Console.WriteLine("Натиснете Enter, за да продължите...");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }

        static void DisplayMenu()
        {
            Console.WriteLine("=== ГЛАВНО МЕНЮ ===");
            Console.WriteLine("1. Добави нов разход");
            Console.WriteLine("2. Преглед на всички разходи");
            Console.WriteLine("3. Изтрий разход");
            Console.WriteLine("4. Сортирай разходи");
            Console.WriteLine("5. Статистика");
            Console.WriteLine("6. Запази данни във файл");
            Console.WriteLine("7. Изход (автоматично запазва)");
            Console.WriteLine();
        }

        static void AddNewExpense()
        {
            Console.WriteLine("=== ДОБАВЯНЕ НА РАЗХОД ===");

            try
            {
                Console.Write("Въведете сума: ");
                decimal amount = decimal.Parse(Console.ReadLine());

                Console.Write("Въведете категория: ");
                string category = Console.ReadLine();

                Console.Write("Въведете дата (yyyy-MM-dd) или натиснете Enter за днешна дата: ");
                string dateInput = Console.ReadLine();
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
                Console.WriteLine($"Разходът беше добавен успешно с ID: {expenseManager.GetAll().Count}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Грешен формат на данните! Моля, опитайте отново.");
            }
        }

        static void ViewAllExpenses()
        {
            var expenses = expenseManager.GetAll();

            if (expenses.Count == 0)
            {
                Console.WriteLine("Няма записани разходи.");
                return;
            }

            Console.WriteLine("=== ВСИЧКИ РАЗХОДИ ===");
            Console.WriteLine("{0,-5} {1,-15} {2,-20} {3,-10}", "ID", "Дата", "Категория", "Сума");
            Console.WriteLine(new string('-', 60));

            foreach (var expense in expenses)
            {
                Console.WriteLine("{0,-5} {1,-15:yyyy-MM-dd} {2,-20} {3,-10:C2}",
                    expense.Id, expense.Date, expense.Category, expense.Amount);
            }

            Console.WriteLine(new string('-', 60));
            Console.WriteLine($"Общ брой разходи: {expenses.Count}");
        }

        static bool DeleteExpense()
        {
            ViewAllExpenses();

            if (expenseManager.GetAll().Count == 0)
                return false;

            try
            {
                Console.Write("Въведете ID на разход за изтриване: ");
                int id = int.Parse(Console.ReadLine());

                bool success = expenseManager.DeleteExpense(id);
                if (success)
                {
                    Console.WriteLine($"Разходът с ID {id} беше изтрит успешно.");
                    return true;
                }
                else
                {
                    Console.WriteLine($"Разход с ID {id} не беше намерен.");
                    return false;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Моля, въведете валидно число за ID.");
                return false;
            }
        }

        static void SortExpenses()
        {
            if (expenseManager.GetAll().Count == 0)
            {
                Console.WriteLine("Няма разходи за сортиране.");
                return;
            }

            Console.WriteLine("=== СОРТИРАНЕ НА РАЗХОДИ ===");
            Console.WriteLine("1. По сума (възходящо)");
            Console.WriteLine("2. По дата (възходящо)");
            Console.WriteLine("3. По категория (азбучно)");
            Console.Write("Изберете начин на сортиране: ");

            string choice = Console.ReadLine();
            List<Expense> sortedExpenses = null;

            switch (choice)
            {
                case "1":
                    sortedExpenses = sortingService.SortByAmount(expenseManager.GetAll());
                    Console.WriteLine("Сортирано по сума:");
                    break;
                case "2":
                    sortedExpenses = sortingService.SortByDate(expenseManager.GetAll());
                    Console.WriteLine("Сортирано по дата:");
                    break;
                case "3":
                    sortedExpenses = sortingService.SortByCategory(expenseManager.GetAll());
                    Console.WriteLine("Сортирано по категория:");
                    break;
                default:
                    Console.WriteLine("Невалиден избор.");
                    return;
            }

            Console.WriteLine("{0,-5} {1,-15} {2,-20} {3,-10}", "ID", "Дата", "Категория", "Сума");
            Console.WriteLine(new string('-', 60));

            foreach (var expense in sortedExpenses)
            {
                Console.WriteLine("{0,-5} {1,-15:yyyy-MM-dd} {2,-20} {3,-10:C2}",
                    expense.Id, expense.Date, expense.Category, expense.Amount);
            }
        }

        static void ShowStatistics()
        {
            var expenses = expenseManager.GetAll();

            if (expenses.Count == 0)
            {
                Console.WriteLine("Няма разходи за статистика.");
                return;
            }

            Console.WriteLine("=== СТАТИСТИКА ===");

            decimal total = statisticsService.GetTotal(expenses);
            decimal average = statisticsService.GetAverage(expenses);
            var maxExpense = statisticsService.GetMaxExpense(expenses);
            var byCategory = statisticsService.GetByCategory(expenses);

            Console.WriteLine($"Обща сума на разходите: {total:C2}");
            Console.WriteLine($"Средна стойност на разход: {average:C2}");

            if (maxExpense != null)
            {
                Console.WriteLine($"Най-голям разход: {maxExpense.Amount:C2} ({maxExpense.Category} на {maxExpense.Date:yyyy-MM-dd})");
            }

            Console.WriteLine("\nРазходи по категории:");
            Console.WriteLine("{0,-20} {1,-15}", "Категория", "Обща сума");
            Console.WriteLine(new string('-', 35));

            foreach (var category in byCategory)
            {
                Console.WriteLine("{0,-20} {1,-15:C2}", category.Key, category.Value);
            }
        }

        static void LoadExpensesFromFile()
        {
            try
            {
                var loadedExpenses = fileService.Load();
                expenseManager.SetExpenses(loadedExpenses);
                Console.WriteLine($"Заредени са {loadedExpenses.Count} разходи от файл.\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Грешка при зареждане от файл: {ex.Message}");
                Console.WriteLine("Ще бъде създаден нов празен списък.\n");
            }
        }

        static void SaveExpensesToFile()
        {
            try
            {
                fileService.Save(expenseManager.GetAll());
                Console.WriteLine($" Файлът е запазен успешно в: {Path.GetFullPath("expenses.txt")}");
                Console.WriteLine($" Брой записи: {expenseManager.GetAll().Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Грешка при запис във файл: {ex.Message}");
            }
        }
    }
    
}
