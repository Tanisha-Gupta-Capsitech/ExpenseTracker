using ExpenseTracker.DTOs;
using ExpenseTracker.Models;
using ExpenseTracker.Repositories;

namespace ExpenseTracker.Services
{
    public class ExpenseService
    {
        private readonly IExpenseRepository _expenseRepository;
        public ExpenseService(IExpenseRepository expenseRepository)
        {
            _expenseRepository = expenseRepository;
        }
       public void Create(CreateExpenseDto dto, string userId)
        {
            var expense = new Expense
            {
                Title = dto.Title,
                Amount = dto.Amount,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            _expenseRepository.Create(expense);
        }
        public List<Expense> GetUserExpenses(string userId) =>
            _expenseRepository.GetByUser(userId);

    }
}