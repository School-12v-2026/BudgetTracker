using PersonalBudgetTracker.Models;
using System.Collections.Generic;
using System.Linq;


namespace PersonalBudgetTracker.Services
{
    public class SortingService
    {
        public List<Expense> SortByAmount(List<Expense> expenses)
            => expenses.OrderBy(e => e.Amount).ToList();

        public List<Expense> SortByDate(List<Expense> expenses)
            => expenses.OrderBy(e => e.Date).ToList();

        public List<Expense> SortByCategory(List<Expense> expenses)
            => expenses.OrderBy(e => e.Category).ToList();


        public List<Expense> SortByName(List<Expense> expenses)
           => expenses.OrderBy(e => e.Name).ToList();

        public List<Expense> SortByStatus(List<Expense> expenses)
            => expenses.OrderBy(e => e.Status).ToList();
    }
}