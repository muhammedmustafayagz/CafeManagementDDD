using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Context
{
    public class RepositoryContext : DbContext
    {
        public RepositoryContext(DbContextOptions<RepositoryContext> options)
            : base(options)
        {
        }


        public DbSet<Employee> Employees { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<OrderDetails> OrderDetails { get; set; }
        public DbSet<Orders> Orders { get; set; }
        public DbSet<Payments> Payments { get; set; }
        public DbSet<ProductCategories> ProductCategories { get; set; }
        public DbSet<Products> Products { get; set; }
        public DbSet<Recipes> Recipes { get; set; }
        public DbSet<Stocks> Stocks { get; set; }
        public DbSet<Table> Table { get; set; }
        public DbSet<Reservation> Reservation { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<Role> Role { get; set; }
        public DbSet<UserRole> UserRole { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            // STOCK - PRODUCT
            modelBuilder.Entity<Stocks>()
                .HasOne(x => x.Products)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);





            // RECIPE - PRODUCT
            modelBuilder.Entity<Recipes>()
                .HasOne(x => x.Products)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);



            // RESERVATION - TABLE
            modelBuilder.Entity<Reservation>()
                .HasOne(x => x.Table)
                .WithMany()
                .HasForeignKey(x => x.TableId)
                .OnDelete(DeleteBehavior.Restrict);



            // ORDER DETAIL - ORDER
            modelBuilder.Entity<OrderDetails>()
                .HasOne(x => x.Orders)
                .WithMany(x => x.OrderDetails)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);



            // ORDER DETAIL - PRODUCT
            modelBuilder.Entity<OrderDetails>()
                .HasOne(x => x.Products)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);



            // -----------------------------
            // DECIMAL PRECISION SETTINGS
            // -----------------------------


            // Product Price
            modelBuilder.Entity<Products>()
                .Property(x => x.Price)
                .HasPrecision(18, 2);



            // Order Total Price
            modelBuilder.Entity<Orders>()
                .Property(x => x.TotalPrice)
                .HasPrecision(18, 2);



            // Order Detail Unit Price
            modelBuilder.Entity<OrderDetails>()
                .Property(x => x.UnitPrice)
                .HasPrecision(18, 2);



            // Order Detail Total Price
            modelBuilder.Entity<OrderDetails>()
                .Property(x => x.TotalPrice)
                .HasPrecision(18, 2);



            // Payment Amount
            modelBuilder.Entity<Payments>()
                .Property(x => x.Amount)
                .HasPrecision(18, 2);



            // Expense Amount
            modelBuilder.Entity<Expense>()
                .Property(x => x.Amount)
                .HasPrecision(18, 2);



            // Employee Salary
            modelBuilder.Entity<Employee>()
                .Property(x => x.Salary)
                .HasPrecision(18, 2);



            // Stock Quantity
            modelBuilder.Entity<Stocks>()
                .Property(x => x.Quantity)
                .HasPrecision(18, 3);




            // Recipe Quantity
            modelBuilder.Entity<Recipes>()
                .Property(x => x.Quantity)
                .HasPrecision(18, 3);

            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.HasKey(x => x.Id);



                entity.HasOne(x => x.User)
                    .WithMany()
                    .HasForeignKey(x => x.User_Id)
                    .OnDelete(DeleteBehavior.Restrict);



                entity.HasOne(x => x.Role)
                    .WithMany()
                    .HasForeignKey(x => x.Role_Id)
                    .OnDelete(DeleteBehavior.Restrict);
            });

        }



        public override Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {

            var entries = ChangeTracker
                .Entries<BaseEntity>();


            foreach (var entry in entries)
            {

                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreateddDate = DateTime.UtcNow;
                    entry.Entity.CreatedBy = "system";
                    entry.Entity.IsDeleted = false;
                    entry.Entity.IsActive = true;
                }


                else if (entry.State == EntityState.Modified)
                {

                    if (entry.Entity.IsDeleted)
                    {
                        entry.Entity.DeleteDate = DateTime.UtcNow;
                        entry.Entity.DeletedBy = "system";
                        entry.Entity.IsActive = false;
                    }

                    else
                    {
                        entry.Entity.LastModifiedDate = DateTime.UtcNow;
                        entry.Entity.LastModifiedBy = "system";
                        entry.Entity.IsActive = true;
                        entry.Entity.IsDeleted = false;
                    }

                }

            }


            return base.SaveChangesAsync(cancellationToken);
        }
    }
}