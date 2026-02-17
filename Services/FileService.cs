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
                    $"{e.Id}|{e.Amount}|{e.Category}|{e.Date:yyyy-MM-dd}");

            File.WriteAllLines(filePath, lines);
        }

        public List<Expense> Load()
        {
            if (!File.Exists(filePath))
                return new List<Expense>();
            }

            try
            {
                return File.ReadAllLines(filePath)
                    .Select(line =>

            return File.ReadAllLines(filePath)
                .Select(line =>
                {
                    var p = line.Split('|');
                    return new Expense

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