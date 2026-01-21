using ExpenseTracker.Models;
using ExpenseTracker.Data;
using MongoDB.Driver;

namespace ExpenseTracker.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly MongoDbContext _context;

        public UserRepository(MongoDbContext context)
        {
            _context=context;
        }
        public User GetByEmail(string email)=>
         _context.Users.Find(u=>u.Email==email).FirstOrDefault();
        

        public void Create(User user)
        {
            _context.Users.InsertOne(user);
        }
    }
}