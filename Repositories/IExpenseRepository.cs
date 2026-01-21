using ExpenseTracker.Models;

namespace ExpenseTracker.Repositories
{
    public interface IExpenseRepository
    {
        void Create(Expense expense);
        List<Expense> GetByUser(string UserId);
    }
}