using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FinanceExpenseTracker.Data;
using FinanceExpenseTracker.Models;

namespace FinanceExpenseTracker.Pages.Reports
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetBalance { get; set; }

        public List<CategorySummaryViewModel> CategorySummary { get; set; } = new List<CategorySummaryViewModel>();
        public List<DailySummaryViewModel> Last7DaysData { get; set; } = new List<DailySummaryViewModel>();
        // Precomputed arrays for charts (LINQ extraction)
        public List<string> SpendingLabels { get; set; } = new List<string>();
        public List<decimal> SpendingExpenses { get; set; } = new List<decimal>();

        public List<string> CategoryLabels { get; set; } = new List<string>();
        public List<decimal> CategoryTotals { get; set; } = new List<decimal>();

        public async Task OnGetAsync()
        {
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            // Get all expenses for current month
            var currentMonthExpenses = await _context.Expenses
                .Include(e => e.Category)
                .Where(e => e.Date.Month == currentMonth && e.Date.Year == currentYear)
                .ToListAsync();

            // Calculate totals
            TotalIncome = currentMonthExpenses.Where(e => e.Amount > 0).Sum(e => e.Amount);
            TotalExpenses = currentMonthExpenses.Where(e => e.Amount < 0).Sum(e => e.Amount);
            NetBalance = TotalIncome + TotalExpenses; // TotalExpenses is negative

            // Category summary (only expenses)
            var catSummary = currentMonthExpenses
                .Where(e => e.Amount < 0)
                .GroupBy(e => e.Category?.Name ?? "Uncategorized")
                .Select(g => new
                {
                    Name = g.Key,
                    Total = g.Sum(e => e.Amount),
                    Count = g.Count()
                })
                .OrderByDescending(c => Math.Abs(c.Total))
                .ToList();

            CategorySummary = catSummary
                .Select(c => new CategorySummaryViewModel
                {
                    CategoryName = c.Name,
                    TotalAmount = c.Total,
                    TransactionCount = c.Count
                })
                .ToList();

            // Extract labels and totals for category chart using LINQ
            CategoryLabels = catSummary.Select(c => c.Name).ToList();
            CategoryTotals = catSummary.Select(c => Math.Abs(c.Total)).ToList();

            // Last 7 days data for line chart
            var sevenDaysAgo = DateTime.Now.AddDays(-6).Date;
            var last7Days = await _context.Expenses
                .Where(e => e.Date >= sevenDaysAgo)
                .ToListAsync();

            Last7DaysData = Enumerable.Range(0, 7)
                .Select(i =>
                {
                    var date = DateTime.Now.AddDays(-6 + i).Date;
                    var dayExpenses = last7Days.Where(e => e.Date.Date == date);

                    return new DailySummaryViewModel
                    {
                        Date = date,
                        DayName = date.ToString("MMM dd"),
                        Income = dayExpenses.Where(e => e.Amount > 0).Sum(e => e.Amount),
                        Expenses = dayExpenses.Where(e => e.Amount < 0).Sum(e => e.Amount)
                    };
                })
                .ToList();

            // Extract labels and expenses for spending chart using LINQ
            SpendingLabels = Last7DaysData.Select(d => d.DayName).ToList();
            SpendingExpenses = Last7DaysData.Select(d => Math.Abs(d.Expenses)).ToList();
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
            public decimal Income { get; set; }
            public decimal Expenses { get; set; }
        }
    }
}