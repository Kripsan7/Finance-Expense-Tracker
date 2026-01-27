using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FinanceExpenseTracker.Data;

namespace FinanceExpenseTracker.Pages.Reports
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public decimal TotalBudget { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal Remaining { get; set; }
        public List<CategorySummaryViewModel> CategorySummary { get; set; } = new();
        public List<DailySummaryViewModel> Last7DaysData { get; set; } = new();

        public async Task OnGetAsync()
        {
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            // Get current month's budget
            var budget = await _context.Budgets
                .FirstOrDefaultAsync(b => b.Month == currentMonth && b.Year == currentYear);

            TotalBudget = budget?.Amount ?? 0;

            // Get all expenses for current month
            var expenses = await _context.Expenses
                .Include(e => e.Category)
                .Where(e => e.Date.Month == currentMonth && e.Date.Year == currentYear)
                .ToListAsync();

            TotalExpenses = expenses.Sum(e => e.Amount);
            Remaining = TotalBudget - TotalExpenses;

            // Category summary
            CategorySummary = expenses
                .GroupBy(e => e.Category?.Name ?? "Uncategorized")
                .Select(g => new CategorySummaryViewModel
                {
                    CategoryName = g.Key,
                    TotalAmount = g.Sum(e => e.Amount),
                    TransactionCount = g.Count()
                })
                .OrderByDescending(c => c.TotalAmount)
                .ToList();

            // Last 7 days spending
            var sevenDaysAgo = DateTime.Now.AddDays(-6).Date;
            var recentExpenses = await _context.Expenses
                .Where(e => e.Date >= sevenDaysAgo)
                .ToListAsync();

            Last7DaysData = Enumerable.Range(0, 7)
                .Select(i =>
                {
                    var date = DateTime.Now.AddDays(-6 + i).Date;
                    var dayExpenses = recentExpenses
                        .Where(e => e.Date.Date == date)
                        .Sum(e => e.Amount);

                    return new DailySummaryViewModel
                    {
                        Date = date,
                        DayName = date.ToString("MMM dd"),
                        Expenses = dayExpenses
                    };
                })
                .ToList();
        }

        public class CategorySummaryViewModel
        {
            public string CategoryName { get; set; } = string.Empty;
            public decimal TotalAmount { get; set; }
            public int TransactionCount { get; set; }
        }

        public class DailySummaryViewModel
        {
            public DateTime Date { get; set; }
            public string DayName { get; set; } = string.Empty;
            public decimal Expenses { get; set; }
        }
    }
}