using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Ont3010_Project_YA2024.Models.admin;
using Ont3010_Project_YA2024.Models.CustomerLiaison;
using Ont3010_Project_YA2024.Models.InventoryLiaison;
using Ont3010_Project_YA2024.Models;




namespace Ont3010_Project_YA2024.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }


        public DbSet<Employee> Employees { get; set; }
        public DbSet<Business> Businesses { get; set; }
        public DbSet<Setting> Settings { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Fridge> Fridges { get; set; }
        public DbSet<FridgeAllocation> FridgeAllocations { get; set; }
        public DbSet<ScrappedFridge> ScrappedFridges { get; set; }
        public DbSet<ProcessAllocation> ProcessAllocations { get; set; }
        public DbSet<PurchaseRequest> PurchaseRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure Fridge entity
            modelBuilder.Entity<Fridge>()
                .HasKey(f => new { f.FridgeId, f.SerialNumber });

            modelBuilder.Entity<Fridge>()
                .Property(f => f.FridgeId)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Fridge>()
                .Property(f => f.SerialNumber)
                .IsRequired();

             // Configure FridgeAllocation entity
    modelBuilder.Entity<FridgeAllocation>()
        .HasKey(fa => fa.FridgeAllocationId);

    modelBuilder.Entity<FridgeAllocation>()
        .HasOne(fa => fa.Fridge)
        .WithMany(f => f.FridgeAllocations) // Adjust if necessary
        .HasForeignKey(fa => new { fa.FridgeId, fa.SerialNumber })
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<FridgeAllocation>()
        .HasOne(fa => fa.Customer)
        .WithMany(c => c.FridgeAllocations) // Adjust if necessary
        .HasForeignKey(fa => fa.CustomerId)
        .OnDelete(DeleteBehavior.Restrict);

            // Configure ProcessAllocation entity
            modelBuilder.Entity<ProcessAllocation>()
                .HasOne(pa => pa.FridgeAllocation)
                .WithMany(fa => fa.ProcessAllocations) // Adjust as per your navigation property
                .HasForeignKey(pa => pa.FridgeAllocationId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProcessAllocation>()
                .HasOne(pa => pa.Fridge)
                .WithMany(f => f.ProcessAllocations) // Adjust as per your navigation property
                .HasForeignKey(pa => new { pa.FridgeId, pa.SerialNumber })
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProcessAllocation>()
                .HasOne(pa => pa.Customer)
                .WithMany(c => c.ProcessAllocations) // Adjust as per your navigation property
                .HasForeignKey(pa => pa.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure PurchaseRequest entity
            modelBuilder.Entity<PurchaseRequest>()
                .HasOne(pr => pr.Fridge)
                .WithMany(f => f.PurchaseRequests) // Adjust as per your navigation property
                .HasForeignKey(pr => new { pr.FridgeId, pr.SerialNumber })
                .OnDelete(DeleteBehavior.Restrict);

            // Configure ScrappedFridge entity
            modelBuilder.Entity<ScrappedFridge>()
                .HasOne(sf => sf.Fridge)
                .WithMany(f => f.ScrappedFridges) // Adjust as per your navigation property
                .HasForeignKey(sf => new { sf.FridgeId, sf.FridgeSerialNumber })
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }




    }
}