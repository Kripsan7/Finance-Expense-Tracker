using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FinanceExpenseTracker.Data;
using FinanceExpenseTracker.Models;

namespace FinanceExpenseTracker.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public decimal CurrentMonthIncome { get; set; }
        public decimal CurrentMonthExpenses { get; set; }
        public decimal NetBalance { get; set; }
        public int TotalTransactions { get; set; }
        public int TotalBudgets { get; set; }
        public int TotalExpenseTransactions { get; set; }
        public int TotalCategories { get; set; }
        public List<Expense> RecentTransactions { get; set; } = new List<Expense>();

        public async Task OnGetAsync()
        {
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            // Get current month expenses
            var currentMonthExpenses = await _context.Expenses
                .Include(e => e.Category)
                .Where(e => e.Date.Month == currentMonth && e.Date.Year == currentYear)
                .ToListAsync();

            // Calculate stats
            CurrentMonthIncome = currentMonthExpenses.Where(e => e.Amount > 0).Sum(e => e.Amount);
            CurrentMonthExpenses = currentMonthExpenses.Where(e => e.Amount < 0).Sum(e => e.Amount);
            NetBalance = CurrentMonthIncome + CurrentMonthExpenses;
            TotalTransactions = currentMonthExpenses.Count;

            // Get total counts
            TotalBudgets = await _context.Budgets.CountAsync();
            TotalExpenseTransactions = await _context.Expenses.CountAsync();
            TotalCategories = await _context.Categories.CountAsync();

            // Get recent transactions
            RecentTransactions = await _context.Expenses
                .Include(e => e.Category)
                .OrderByDescending(e => e.Date)
                .Take(5)
                .ToListAsync();
        }
    }
}