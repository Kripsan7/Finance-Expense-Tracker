using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FinanceExpenseTracker.Data;

namespace FinanceExpenseTracker.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public int TotalBudgets { get; set; }
        public int TotalExpenseTransactions { get; set; }
        public int TotalCategories { get; set; }

        public async Task OnGetAsync()
        {
            // Get total counts for the navigation cards
            TotalBudgets = await _context.Budgets.CountAsync();
            TotalExpenseTransactions = await _context.Expenses.CountAsync();
            TotalCategories = await _context.Categories.CountAsync();
        }
    }
}