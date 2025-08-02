using Microsoft.EntityFrameworkCore;
using BikeSharedLibrary;
namespace BikeAPI.Models
{
    public class ApplicationDBContext :DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Bikes>()
                .HasNoKey();
        }
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext>options) :base(options)
        {

        }
        public DbSet<Bikes> BikesBrand { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<Orders> Orders { get; set; }
        public DbSet<Products> Products { get; set; }
        public DbSet<Order_items> Order_items { get; set; }
        public DbSet<Customers> Customers { get; set; }

        public DbSet<Staffs> Staffs { get; set; }
        public DbSet<Stocks> Stocks { get; set; }
        public DbSet<Stores> Stores { get; set; }

    }
}
