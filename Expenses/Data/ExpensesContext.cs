using Microsoft.EntityFrameworkCore;
using Expenses.Models;

namespace Expenses.Data;

public class ExpensesContext : DbContext
{
    public ExpensesContext(DbContextOptions<ExpensesContext> options)
        : base(options)
    {
    }

    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Account> Accounts => Set<Account>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Expense>().Property(x => x.Amount)
            .HasConversion<double>();

        b.Entity<Expense>().Property(x => x.PlannedAmount)
            .HasConversion<double>();

        b.Entity<Expense>()
            .HasIndex(x => new
            {
                x.Title,
                x.SpentOn,
                x.Amount,
                x.PaymentMethod
            })
            .IsUnique();

        b.Entity<Expense>()
            .HasOne(x => x.Category)
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<Expense>()
            .HasOne(x => x.Account)
            .WithMany()
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}