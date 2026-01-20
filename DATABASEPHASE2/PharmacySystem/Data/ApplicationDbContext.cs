using Microsoft.EntityFrameworkCore;
using PharmacySystem.Models;

namespace PharmacySystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<Customer> Customers { get; set; } 
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Batch> Batches { get; set; }
    }
}