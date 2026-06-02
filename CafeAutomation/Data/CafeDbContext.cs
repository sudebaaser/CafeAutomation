using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using CafeAutomation.Models;

namespace CafeAutomation.Data
{
    
    public class CafeDbContext : DbContext
    {
        
        public CafeDbContext() : base("name=CafeDB")
        {
            Database.SetInitializer<CafeDbContext>(null);
        }

        public DbSet<Customer> Customers { get; set; }

       
        public DbSet<Category> Categories { get; set; }

        
        public DbSet<Product> Products { get; set; }

       
        public DbSet<Order> Orders { get; set; }

       
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

           
            modelBuilder.Entity<Product>()
                .HasRequired(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.Category_Id)
                .WillCascadeOnDelete(false);

            
            modelBuilder.Entity<Product>()
                .Property(p => p.Product_Price)
                .HasPrecision(10, 2);

            
            modelBuilder.Entity<Order>()
                .HasRequired(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.Customer_Id)
                .WillCascadeOnDelete(false);

           
            modelBuilder.Entity<Order>()
                .HasRequired(o => o.Product)
                .WithMany(p => p.Orders)
                .HasForeignKey(o => o.Product_Id)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}
