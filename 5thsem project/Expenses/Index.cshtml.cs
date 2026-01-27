using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FinanceExpenseTracker.Data;
using FinanceExpenseTracker.Models;

namespace FinanceExpenseTracker.Pages.Expenses
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Expense> Expenses { get; set; } = new List<Expense>();
        public decimal TotalAmount { get; set; }

        public async Task OnGetAsync()
        {
            Expenses = await _context.Expenses
                .Include(e => e.Category)
                .Include(e => e.Budget)
                .OrderByDescending(e => e.Date)
                .ToListAsync();

            TotalAmount = Expenses.Sum(e => Math.Abs(e.Amount));
        }
    }
}