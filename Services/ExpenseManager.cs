using PersonalBudgetTracker.Models;
using System;
using System.Collections.Generic;
using System.Linq;


namespace PersonalBudgetTracker.Services
{
    public class ExpenseManager
    {
        private List<Expense> expenses = new List<Expense>();

        public List<Expense> GetAll() => expenses;

        // Актуализиран метод с Name и Status
        public void AddExpense(decimal amount, string category, DateTime date, string name = "", string status = "Planned")
        {
            expenses.Add(new Expense
            {
                Id = expenses.Count + 1,
                Amount = amount,
                Category = category,
                Date = date,
                Name = name,
                Status = status
            });
        }

        public bool DeleteExpense(int id)
        {
            var exp = expenses.FirstOrDefault(e => e.Id == id);
            if (exp == null) return false;

            expenses.Remove(exp);
            RecalculateIds();
            return true;
        }

        private void RecalculateIds()
        {
            for (int i = 0; i < expenses.Count; i++)
                expenses[i].Id = i + 1;
        }

        public void SetExpenses(List<Expense> loaded)
        {
            expenses = loaded;
        }

        // Нов метод за ъпдейт на статус
        public bool UpdateStatus(int id, string newStatus)
        {
            var exp = expenses.FirstOrDefault(e => e.Id == id);
            if (exp == null) return false;

            exp.Status = newStatus;
            return true;
        }
    }
}
