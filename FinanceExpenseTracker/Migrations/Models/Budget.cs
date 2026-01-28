namespace FinanceExpenseTracker.Models
{
    public class Budget
    {
        public int BudgetId { get; set; }
      
        public decimal Amount { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        //Navigation
        public List<Expense> Expenses { get; set; } = new List<Expense>();
    }
}