using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FinanceExpenseTracker.Data;
using FinanceExpenseTracker.Models;

namespace FinanceExpenseTracker.Pages.Expenses
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Expense Expense { get; set; } = new Expense();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var expense = await _context.Expenses
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.ExpenseId == id);

            if (expense == null)
            {
                return NotFound();
            }

            Expense = expense;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var expense = await _context.Expenses.FindAsync(Expense.ExpenseId);

            if (expense == null)
            {
                return NotFound();
            }

            _context.Expenses.Remove(expense);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}