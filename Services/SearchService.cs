using PersonalBudgetTracker.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalBudgetTracker.Services
{
    internal class SearchService
    {
        // Търсене по име (case-insensitive, частично съвпадение)
        public List<Expense> SearchByName(List<Expense> expenses, string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return new List<Expense>();

            return expenses
                .Where(e => e.Name != null &&
                           e.Name.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
        }

        // Търсене по статус (точно съвпадение)
        public List<Expense> SearchByStatus(List<Expense> expenses, string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return new List<Expense>();

            return expenses
                .Where(e => e.Status != null &&
                           e.Status.Equals(status, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Комбинирано търсене
        public List<Expense> SearchByNameAndStatus(List<Expense> expenses, string name, string status)
        {
            var results = expenses.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                results = results.Where(e => e.Name != null &&
                    e.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                results = results.Where(e => e.Status != null &&
                    e.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
            }

            return results.ToList();
        }

        // Валидни статуси
        public List<string> GetValidStatuses()
        {
            return new List<string> { "Planned", "Paid", "Cancelled" };
        }
    }
}
