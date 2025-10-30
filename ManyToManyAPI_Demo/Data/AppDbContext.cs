using ManyToManyAPI_Demo.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace ManyToManyAPI_Demo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<BookOrder> BookOrders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Many-to-many configuration using Fluent API
            modelBuilder.Entity<BookOrder>()
                .HasOne(b => b.Book)
                .WithMany(o => o.Orders)
                .HasForeignKey(b => b.BookId);

            modelBuilder.Entity<BookOrder>()
                .HasOne(o => o.Order)
                .WithMany(b => b.Books)
                .HasForeignKey(o => o.OrderId);
        }
    }
}
