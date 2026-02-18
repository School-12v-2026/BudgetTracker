using PersonalBudgetTracker.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PersonalBudgetTracker.Services
{
    public class FileService
    {
        private string filePath;

        public FileService(string username)
        {
            string projectPath = Directory
                .GetParent(Directory.GetCurrentDirectory())
                .Parent
                .Parent
                .FullName;

            filePath = Path.Combine(projectPath, $"expenses_{username}.txt");
        }

        public void Save(List<Expense> expenses)
        {
            try
            {
                var lines = expenses.Select(e =>
                    $"{e.Id}|{e.Amount}|{e.Category}|{e.Date:yyyy-MM-dd}|{e.Name}|{e.Status}");
                File.WriteAllLines(filePath, lines);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Грешка при запис: {ex.Message}");
            }
        }

        public List<Expense> Load()
        {
            if (!File.Exists(filePath))
                return new List<Expense>();

            try
            {
                return File.ReadAllLines(filePath)
                    .Select(line =>
                    {
                        var parts = line.Split('|');

                        // Проверка за обратна съвместимост - ако файлът е стар (без Name и Status)
                        if (parts.Length >= 6)
                        {
                            return new Expense
                            {
                                Id = int.Parse(parts[0]),
                                Amount = decimal.Parse(parts[1]),
                                Category = parts[2],
                                Date = DateTime.Parse(parts[3]),
                                Name = parts[4],
                                Status = parts[5]
                            };
                        }
                        else
                        {
                            // Стар формат - задаваме стойности по подразбиране
                            return new Expense
                            {
                                Id = int.Parse(parts[0]),
                                Amount = decimal.Parse(parts[1]),
                                Category = parts[2],
                                Date = DateTime.Parse(parts[3]),
                                Name = "",  // Празно име за стари записи
                                Status = "Paid"  // Статус по подразбиране
                            };
                        }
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