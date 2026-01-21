using ExpenseTracker.Models;

namespace ExpenseTracker.Repositories
{
    public interface IUserRepository
    {
        User GetByEmail(string email);
        void Create(User user);
    }
}