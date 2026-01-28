namespace FinanceExpenseTracker.Models
{
    public class Expense
    {
        public int ExpenseId { get; set; }
        public int BudgetId { get; set; }
        public int CategoryId { get; set; }

        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }

        //Navigation properties
        public Budget? Budget { get; set; }
        public Category? Category { get; set; }
    }
}