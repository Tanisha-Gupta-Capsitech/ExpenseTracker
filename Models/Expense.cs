using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ExpenseTracker.Models
{
    public class Expense
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id {get; set;}

        public string UserId { get; set; }
        public string Title { get; set; }
        public double Amount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}