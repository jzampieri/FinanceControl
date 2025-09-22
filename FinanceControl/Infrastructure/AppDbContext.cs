using FinanceControl.Domain;
using Microsoft.EntityFrameworkCore;

namespace FinanceControl.Infrastructure;

public class AppDbContext : DbContext
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Expense> Expenses => Set<Expense>();

    public string DbPath { get; }

    public AppDbContext()
    {
        // banco local na pasta do executável
        DbPath = Path.Combine(AppContext.BaseDirectory, "finance.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={DbPath}");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>()
            .Property(p => p.Name)
            .HasMaxLength(80)
            .IsRequired();

        modelBuilder.Entity<Expense>()
            .Property(p => p.Amount)
            .HasPrecision(18, 2);

        // Seed opcional
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Alimentação" },
            new Category { Id = 2, Name = "Transporte" },
            new Category { Id = 3, Name = "Lazer" }
        );
    }
}
