using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FinanceExpenseTracker.Data;

namespace FinanceExpenseTracker.Pages.Budgets
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public List<FinanceExpenseTracker.Models.Budget> Budgets { get; set; } = new List<FinanceExpenseTracker.Models.Budget>();

        public async Task OnGetAsync()
        {
            Budgets = await _context.Budgets
                .OrderByDescending(b => b.Year)
                .ThenByDescending(b => b.Month)
                .ToListAsync();
        }
    }
}