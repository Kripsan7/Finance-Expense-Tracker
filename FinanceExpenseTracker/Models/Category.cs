namespace FinanceExpenseTracker.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;  //if no value is assigned, it defaults to an empty string
        public string Description { get; set; } = string.Empty;
        
        //Navigation
        public List<Expense> Expenses { get; set; } = new List<Expense>(); //full initialization to avoid null reference issues
    }
}