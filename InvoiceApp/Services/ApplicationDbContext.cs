using Microsoft.EntityFrameworkCore;

namespace InvoiceApp.Services
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions options): base(options)
        {
            
        }

        public DbSet<Models.Invoice> Invoices { get; set; } = null!;
    }
}
