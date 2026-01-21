namespace ExpenseTracker.DTOs
{
    public class CreateExpenseDto
    {
        public string Title { get; set; }=null!;
        public double Amount { get; set; }
    }
}
