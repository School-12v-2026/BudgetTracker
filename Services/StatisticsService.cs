using PersonalBudgetTracker.Models;
using System.Collections.Generic;
using System.Linq;

namespace PersonalBudgetTracker.Services
{
    public class StatisticsService
    {
        public decimal GetTotal(List<Expense> expenses)
            => expenses.Sum(e => e.Amount);

        public Expense GetMaxExpense(List<Expense> expenses)
                    => expenses.OrderByDescending(e => e.Amount).FirstOrDefault();

        public decimal GetAverage(List<Expense> expenses)
            => expenses.Count == 0 ? 0 : expenses.Average(e => e.Amount);

        public Dictionary<string, decimal> GetByCategory(List<Expense> expenses)
        {
            return expenses
                .GroupBy(e => e.Category)
                .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));
        }
    }
}
