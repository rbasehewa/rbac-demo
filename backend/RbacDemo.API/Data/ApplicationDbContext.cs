using Microsoft.EntityFrameworkCore;
using RbacDemo.API.Models;

namespace RbacDemo.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AuditLog>().HasData(
            new AuditLog
            {
                Id = 1,
                UserId = "auth0|demo1",
                UserEmail = "ryanmaddumahewa+HR@outlook.com",
                Action = "Login",
                Resource = "Dashboard",
                Timestamp = DateTime.UtcNow.AddHours(-2),
                Details = "User logged in successfully",
                IpAddress = "192.168.1.100"
            },
            new AuditLog
            {
                Id = 2,
                UserId = "auth0|demo2",
                UserEmail = "ryanmaddumahewa+ADMIN@outlook.com",
                Action = "Created User",
                Resource = "User Management",
                Timestamp = DateTime.UtcNow.AddHours(-1),
                Details = "Created new user account",
                IpAddress = "192.168.1.101"
            },
            new AuditLog
            {
                Id = 3,
                UserId = "auth0|demo1",
                UserEmail = "ryanmaddumahewa+HR@outlook.com",
                Action = "View Report",
                Resource = "Reports",
                Timestamp = DateTime.UtcNow.AddMinutes(-30),
                Details = "Viewed monthly sales report",
                IpAddress = "192.168.1.100"
            }
        );

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Auth0Id = "auth0|demo1",
                Email = "ryanmaddumahewa+HR@outlook.com",
                Name = "HR User",
                Role = "HR",
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                LastLoginAt = DateTime.UtcNow.AddHours(-2),
                IsActive = true
            },
            new User
            {
                Id = 2,
                Auth0Id = "auth0|demo2",
                Email = "ryanmaddumahewa+ADMIN@outlook.com",
                Name = "Admin User",
                Role = "Admin",
                CreatedAt = DateTime.UtcNow.AddDays(-60),
                LastLoginAt = DateTime.UtcNow.AddHours(-1),
                IsActive = true
            }
        );
    }
}
