using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PersonalBudgetTracker.Models;

namespace PersonalBudgetTracker.Services
{
    public class FileService
    {
        private const string FilePath = "expenses.txt";

        public void Save(List<Expense> expenses)
        {
            var lines = expenses.Select(e =>
                $"{e.Id}|{e.Amount}|{e.Category}|{e.Date:yyyy-MM-dd}");

            File.WriteAllLines(FilePath, lines);
        }

        public List<Expense> Load()
        {
            if (!File.Exists(FilePath))
                return new List<Expense>();

            return File.ReadAllLines(FilePath)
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
    }
}
