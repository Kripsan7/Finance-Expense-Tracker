using Microsoft.EntityFrameworkCore;

namespace Budget.Models
{
    public class Userdbcontext : DbContext
    {
        public Userdbcontext( DbContextOptions options) : base(options)
        {
            
        }
        public  DbSet<user> Users{ get; set; }
    }
}
