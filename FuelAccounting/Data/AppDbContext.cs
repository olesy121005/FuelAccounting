using FuelAccounting.Models;
using Microsoft.EntityFrameworkCore;

namespace FuelAccounting.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<FuelReceipt> FuelReceipts { get; set; }
        public DbSet<FuelSale> FuelSales { get; set; }
    }
}
