using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FinanceExpenseTracker.Data;

namespace FinanceExpenseTracker.Pages.Budgets
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public FinanceExpenseTracker.Models.Budget Budget { get; set; } = new FinanceExpenseTracker.Models.Budget();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var budget = await _context.Budgets.FindAsync(id);

            if (budget == null)
            {
                return NotFound();
            }

            Budget = budget;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var budget = await _context.Budgets.FindAsync(Budget.BudgetId);

            if (budget == null)
            {
                return NotFound();
            }

            _context.Budgets.Remove(budget);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}