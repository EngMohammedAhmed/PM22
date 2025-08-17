using Microsoft.EntityFrameworkCore;
using PM2.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace PM2.Data
{
 
        public class ApplicationDbContext : DbContext
        {
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
            {
            }

            public DbSet<Customer> Customers { get; set; }
            public DbSet<Order> Orders { get; set; }
            public DbSet<OrderItem> OrderItems { get; set; }
            public DbSet<Product> Products { get; set; }
            public DbSet<Invoice> Invoices { get; set; }
            public DbSet<User> Users { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                // Customer configuration
                modelBuilder.Entity<Customer>(entity =>
                {
                    entity.HasKey(e => e.CustomerId);
                    entity.HasIndex(e => e.Email).IsUnique();
                });

                // Order configuration
                modelBuilder.Entity<Order>(entity =>
                {
                    entity.HasKey(e => e.OrderId);
                    entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
                    entity.HasOne(e => e.Customer)
                          .WithMany(c => c.Orders)
                          .HasForeignKey(e => e.CustomerId);
                });

                // OrderItem configuration
                modelBuilder.Entity<OrderItem>(entity =>
                {
                    entity.HasKey(e => e.OrderItemId);
                    entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
                    entity.Property(e => e.Discount).HasColumnType("decimal(18,2)");
                    entity.HasOne(e => e.Order)
                          .WithMany(o => o.OrderItems)
                          .HasForeignKey(e => e.OrderId);
                    entity.HasOne(e => e.Product)
                          .WithMany(p => p.OrderItems)
                          .HasForeignKey(e => e.ProductId);
                });

                // Product configuration
                modelBuilder.Entity<Product>(entity =>
                {
                    entity.HasKey(e => e.ProductId);
                    entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                });

                // Invoice configuration
                modelBuilder.Entity<Invoice>(entity =>
                {
                    entity.HasKey(e => e.InvoiceId);
                    entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
                    entity.HasOne(e => e.Order)
                          .WithOne(o => o.Invoice)
                          .HasForeignKey<Invoice>(e => e.OrderId);
                });

                // User configuration
                modelBuilder.Entity<User>(entity =>
                {
                    entity.HasKey(e => e.UserId);
                    entity.HasIndex(e => e.Username).IsUnique();
                });
            }
        }
    }

