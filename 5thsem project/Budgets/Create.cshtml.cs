using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FinanceExpenseTracker.Data;
using System.ComponentModel.DataAnnotations;

namespace FinanceExpenseTracker.Pages.Budgets
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public BudgetInput Budget { get; set; } = new BudgetInput();

        public void OnGet()
        {
            // Set default values
            Budget.Month = DateTime.Now.Month;
            Budget.Year = DateTime.Now.Year;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var budget = new FinanceExpenseTracker.Models.Budget
            {
                Month = Budget.Month,
                Year = Budget.Year,
                Amount = Budget.Amount,
                CreatedDate = DateTime.Now
            };

            _context.Budgets.Add(budget);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        // Input model with validation
        public class BudgetInput
        {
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