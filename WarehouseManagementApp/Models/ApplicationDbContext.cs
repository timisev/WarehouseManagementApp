using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace WarehouseManagementApp.Models
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Resource> Resources { get; set; }
        public DbSet<ReceiptDocument> ReceiptDocuments { get; set; }
        public DbSet<UnitsOfMeasurement> UnitsOfMeasurements { get; set; }
        public DbSet<ReceivingResource> ReceivingResources { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            Database.EnsureCreated();
        }
    }
}
