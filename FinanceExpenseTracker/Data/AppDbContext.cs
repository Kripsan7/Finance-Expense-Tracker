using Microsoft.EntityFrameworkCore;
using FinanceExpenseTracker.Models;

namespace FinanceExpenseTracker.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Budget> Budgets { get; set; }
        public DbSet<Expense> Expenses { get; set; }    

        
    }
}