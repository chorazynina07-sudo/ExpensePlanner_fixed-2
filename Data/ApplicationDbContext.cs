using ExpensePlanner.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ExpensePlanner.Data
{
    /// <summary>
    /// Represents the database context for the ExpensePlanner application.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Gets or sets the Expenses table.
        /// </summary>
        public DbSet<Expense> Expenses { get; set; }

        /// <summary>
        /// Gets or sets the ExpenseImages table.
        /// </summary>
        public DbSet<ExpenseImage> ExpenseImages { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Removed mapping for ApplicationUser.CreatedAt because the column is not present
            // and adding it via ALTER TABLE with dynamic default breaks SQLite migrations.
            // If you later add the column to the DB, re-introduce mapping here.

            builder.Entity<Expense>()
                .HasKey(e => e.Id); // Ensure this matches the Id property in the Expense model

            builder.Entity<Expense>()
                .Property(e => e.Price)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Expense>()
                .Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(255);

            builder.Entity<Expense>()
                .Property(e => e.TransactionDate)
                .IsRequired();

            builder.Entity<ExpenseImage>()
                .HasOne(ei => ei.Expense)
                .WithMany(e => e.ExpenseImages)
                .HasForeignKey(ei => ei.ExpenseId);
        }
    }
}
