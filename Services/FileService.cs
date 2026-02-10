using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PersonalBudgetTracker.Models;

namespace PersonalBudgetTracker.Services
{
    public class FileService
    {
        private string filePath;

        public FileService()
        {
            // Намиране на основната папка на проекта (едно ниво нагоре от bin/Debug)
            string projectPath = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName;
            filePath = Path.Combine(projectPath, "expenses.txt");

            Console.WriteLine($"Файлът ще бъде в: {filePath}");
        }

        public void Save(List<Expense> expenses)
        {
            try
            {
                var lines = expenses.Select(e =>
                    $"{e.Id}|{e.Amount}|{e.Category}|{e.Date:yyyy-MM-dd}");

                File.WriteAllLines(filePath, lines);
                Console.WriteLine($"Файлът е запазен!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Грешка при запазване: {ex.Message}");
            }
        }

        public List<Expense> Load()
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Файлът не съществува. Ще бъде създаден при първо запазване.");
                return new List<Expense>();
            }

            try
            {
                return File.ReadAllLines(filePath)
                    .Select(line =>
                    {
                        var p = line.Split('|');
                        return new Expense
                        {
                            Id = int.Parse(p[0]),
                            Amount = decimal.Parse(p[1]),
                            Category = p[2],
                            Date = DateTime.Parse(p[3])
                        };
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Грешка при зареждане: {ex.Message}");
                return new List<Expense>();
            }
        }
    }
}
