using ConsoleApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp1.Infrastructure;

public class RentalDbContext : DbContext
{
    public DbSet<Rental> Rentals { get; set; }

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=localhost,1433;" +
            "Database=CarRental;" +
            "User Id=sa;" +
            "Password=YourStrongPassword123!;" +
            "TrustServerCertificate=True;");
    }
}