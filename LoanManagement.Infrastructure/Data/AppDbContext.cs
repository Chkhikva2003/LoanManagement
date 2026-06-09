using LoadManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<LoanSchedule> LoanSchedules => Set<LoanSchedule>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Global soft-delete query filter
        modelBuilder.Entity<Customer>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Loan>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Payment>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<LoanSchedule>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<AppUser>().HasQueryFilter(e => !e.IsDeleted);

        // Customer
        modelBuilder.Entity<Customer>(e =>
        {
            e.HasIndex(c => c.PersonalNumber).IsUnique();
            e.Property(c => c.FirstName).IsRequired().HasMaxLength(100);
            e.Property(c => c.LastName).IsRequired().HasMaxLength(100);
            e.Property(c => c.PersonalNumber).IsRequired().HasMaxLength(20);
        });

        // Loan
        modelBuilder.Entity<Loan>(e =>
        {
            e.Property(l => l.Amount).HasColumnType("decimal(18,2)");
            e.Property(l => l.InterestRate).HasColumnType("decimal(5,2)");
            e.Property(l => l.MonthlyPayment).HasColumnType("decimal(18,2)");
            e.Property(l => l.Status).HasConversion<string>();

            e.HasOne(l => l.Customer)
             .WithMany(c => c.Loans)
             .HasForeignKey(l => l.CustomerId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // Payment
        modelBuilder.Entity<Payment>(e =>
        {
            e.Property(p => p.Amount).HasColumnType("decimal(18,2)");

            e.HasOne(p => p.Loan)
             .WithMany(l => l.Payments)
             .HasForeignKey(p => p.LoanId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // LoanSchedule
        modelBuilder.Entity<LoanSchedule>(e =>
        {
            e.Property(s => s.PMT).HasColumnType("decimal(18,2)");

            e.HasOne(s => s.Loan)
             .WithMany(l => l.Schedule)
             .HasForeignKey(s => s.LoanId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // AppUser
        modelBuilder.Entity<AppUser>(e =>
        {
            e.HasIndex(u => u.Username).IsUnique();
            e.Property(u => u.Username).IsRequired().HasMaxLength(50);
        });
    }
}