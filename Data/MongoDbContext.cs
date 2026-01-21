using MongoDB.Driver;
using ExpenseTracker.Models;

namespace ExpenseTracker.Data
{
    public class MongoDbContext
    {
        private readonly MongoClient _client;
        private readonly IConfiguration _config;

        public MongoDbContext(IConfiguration config)
        {
            _config = config;

            _client = new MongoClient(
                _config["MONGO_CONN"]); // ✅ FIX
        }

        private IMongoDatabase AuthDatabase =>
            _client.GetDatabase(_config["AUTH_DB"]); // ✅ FIX

        private IMongoDatabase ExpenseDatabase =>
            _client.GetDatabase(_config["EXPENSE_DB"]); // ✅ FIX

        public IMongoCollection<User> Users =>
            AuthDatabase.GetCollection<User>("Users");

        public IMongoCollection<Expense> Expenses =>
            ExpenseDatabase.GetCollection<Expense>("Expenses");
    }
}
