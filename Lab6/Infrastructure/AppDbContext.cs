using Lab6.Core.Computer;
using Lab6.Core.Employee;
using Microsoft.EntityFrameworkCore;

namespace Lab6.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<EmployeeModel> Employees { get; init; }
    public DbSet<ComputerModel> Computers { get; init; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<EmployeeModel>(builder =>
        {
            builder.Property(u => u.LastName)
                .HasMaxLength(120)
                .IsRequired();
            builder.Property(u => u.DepartmentName)
                .HasMaxLength(120)
                .IsRequired();
            builder.Property(u => u.RoomNumber)
                .HasMaxLength(120)
                .IsRequired();
        });
        
        modelBuilder.Entity<ComputerModel>(builder =>
        {
            builder.Property(u => u.Brand)
                .HasMaxLength(120)
                .IsRequired();
            builder.Property(u => u.Model)
                .HasMaxLength(120)
                .IsRequired();
            builder.Property(u => u.DeviceType)
                .HasMaxLength(120)
                .IsRequired();
            builder.Property(u => u.SerialNumber)
                .HasMaxLength(150)
                .IsRequired();
        });

        modelBuilder.Entity<EmployeeModel>()
            .HasIndex(u => u.Id);
        
        modelBuilder.Entity<EmployeeModel>()
            .HasOne(e => e.Computer)
            .WithOne(c => c.Employee)
            .HasForeignKey<ComputerModel>(c => c.EmployeeId)
            .IsRequired();
        
        modelBuilder.Entity<ComputerModel>()
            .HasIndex(u => u.Id);
        
        modelBuilder.Entity<ComputerModel>()
            .HasIndex(u => u.EmployeeId)
            .IsUnique();
        
        modelBuilder.Entity<ComputerModel>()
            .HasIndex(u => u.SerialNumber)
            .IsUnique();
    }
}