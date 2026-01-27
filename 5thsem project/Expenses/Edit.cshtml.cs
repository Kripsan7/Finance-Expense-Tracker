using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FinanceExpenseTracker.Data;
using FinanceExpenseTracker.Models;
using System.ComponentModel.DataAnnotations;

namespace FinanceExpenseTracker.Pages.Expenses
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ExpenseEditModel ExpenseInput { get; set; } = new ExpenseEditModel();

        public List<Category> ExistingCategories { get; set; } = new List<Category>();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var expense = await _context.Expenses
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.ExpenseId == id);

            if (expense == null)
            {
                return NotFound();
            }

            ExpenseInput = new ExpenseEditModel
            {
                ExpenseId = expense.ExpenseId,
                CategoryName = expense.Category?.Name ?? "",
                Amount = Math.Abs(expense.Amount),
                Date = expense.Date,
                Description = expense.Description,
                IsIncome = expense.Amount > 0
            };

            ExistingCategories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ExistingCategories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
                return Page();
            }

            var expense = await _context.Expenses.FindAsync(ExpenseInput.ExpenseId);

            if (expense == null)
            {
                return NotFound();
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

            expense.CategoryId = category.CategoryId;
            expense.Amount = ExpenseInput.IsIncome ? ExpenseInput.Amount : -ExpenseInput.Amount;
            expense.Date = ExpenseInput.Date;
            expense.Description = ExpenseInput.Description ?? "";

            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        public class ExpenseEditModel
        {
            public int ExpenseId { get; set; }

            [Required(ErrorMessage = "Please enter a category name")]
            public string CategoryName { get; set; } = string.Empty;

            [Required]
            [Range(0.01, 999999.99)]
            public decimal Amount { get; set; }

            [Required]
            public DateTime Date { get; set; }

            public string? Description { get; set; }

            public bool IsIncome { get; set; }
        }
    }
}