using ExpenseTracker.Models;
using MongoDB.Driver;
using ExpenseTracker.Data;
namespace ExpenseTracker.Repositories
{
    public class ExpenseRepository : IExpenseRepository
    {
      private readonly MongoDbContext _context;

      public ExpenseRepository(MongoDbContext context)
        {
            _context=context;
        }
        public void Create(Expense expense)
        {
            _context.Expenses.InsertOne(expense);
        }
       public List<Expense> GetByUser(string userId) =>
            _context.Expenses.Find(e => e.UserId == userId).ToList();
    }
    
}