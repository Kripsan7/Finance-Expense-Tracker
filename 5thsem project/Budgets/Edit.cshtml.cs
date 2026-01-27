using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FinanceExpenseTracker.Data;
using System.ComponentModel.DataAnnotations;

namespace FinanceExpenseTracker.Pages.Budgets
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public BudgetInput Budget { get; set; } = new BudgetInput();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var budget = await _context.Budgets.FindAsync(id);

            if (budget == null)
            {
                return NotFound();
            }

            Budget = new BudgetInput
            {
                BudgetId = budget.BudgetId,
                Month = budget.Month,
                Year = budget.Year,
                Amount = budget.Amount
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var budget = await _context.Budgets.FindAsync(Budget.BudgetId);

            if (budget == null)
            {
                return NotFound();
            }

            budget.Month = Budget.Month;
            budget.Year = Budget.Year;
            budget.Amount = Budget.Amount;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BudgetExists(Budget.BudgetId))
                {
                    return NotFound();
                }
                throw;
            }

            return RedirectToPage("./Index");
        }

        private bool BudgetExists(int id)
        {
            return _context.Budgets.Any(e => e.BudgetId == id);
        }

        public class BudgetInput
        {
            public int BudgetId { get; set; }

            [Required(ErrorMessage = "Please select a month")]
            [Range(1, 12, ErrorMessage = "Month must be between 1 and 12")]
            public int Month { get; set; }

            [Required(ErrorMessage = "Please enter a year")]
            [Range(2020, 2100, ErrorMessage = "Year must be between 2020 and 2100")]
            public int Year { get; set; }

            [Required(ErrorMessage = "Please enter a budget amount")]
            [Range(0.01, 999999.99, ErrorMessage = "Amount must be greater than 0")]
            public decimal Amount { get; set; }
        }
    }
}