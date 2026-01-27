using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FinanceExpenseTracker.Data;
using FinanceExpenseTracker.Models;
using System.ComponentModel.DataAnnotations;

namespace FinanceExpenseTracker.Pages.Expenses
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ExpenseInputModel ExpenseInput { get; set; } = new ExpenseInputModel();

        public List<Category> ExistingCategories { get; set; } = new List<Category>();

        public async Task OnGetAsync()
        {
            ExpenseInput.Date = DateTime.Now.Date;
            ExistingCategories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ExistingCategories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
                return Page();
            }

            // Find or create category
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Name.ToLower() == ExpenseInput.CategoryName.ToLower());

            if (category == null)
            {
                // Create new category if it doesn't exist
                category = new Category
                {
                    Name = ExpenseInput.CategoryName,
                    Description = $"Auto-created category: {ExpenseInput.CategoryName}"
                };
                _context.Categories.Add(category);
                await _context.SaveChangesAsync();
            }

            // Get or create budget for this month
            var budget = await _context.Budgets
                .FirstOrDefaultAsync(b => b.Month == ExpenseInput.Date.Month && b.Year == ExpenseInput.Date.Year);

            if (budget == null)
            {
                budget = new Budget
                {
                    Month = ExpenseInput.Date.Month,
                    Year = ExpenseInput.Date.Year,
                    Amount = 1000m,
                    CreatedDate = DateTime.Now
                };
                _context.Budgets.Add(budget);
                await _context.SaveChangesAsync();
            }

            // Create expense
            var expense = new Expense
            {
                CategoryId = category.CategoryId,
                BudgetId = budget.BudgetId,
                Description = ExpenseInput.Description ?? "No description",
                Amount = ExpenseInput.IsIncome ? ExpenseInput.Amount : -ExpenseInput.Amount,
                Date = ExpenseInput.Date
            };

            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        public class ExpenseInputModel
        {
            [Required(ErrorMessage = "Please enter a category name")]
            public string CategoryName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Please enter an amount")]
            [Range(0.01, 999999.99, ErrorMessage = "Amount must be greater than 0")]
            public decimal Amount { get; set; }

            [Required(ErrorMessage = "Please select a date")]
            public DateTime Date { get; set; }

            public string? Description { get; set; }

            public bool IsIncome { get; set; } = false;
        }
    }
}