using ConsoleApp1.Models;
using ConsoleApp1.Repositories;

namespace ConsoleApp1.Infrastructure;

public class EfRentalRepository : IRentalRepository
{
    private readonly RentalDbContext _db;

    public EfRentalRepository(RentalDbContext db)
    {
        _db = db;
    }

    public Rental? GetByBookingNumber(string bookingNumber)
    {
        return _db.Rentals
            .FirstOrDefault(
                r => r.BookingNumber == bookingNumber);
    }

    public bool BookingNumberExists(string bookingNumber)
    {
        return _db.Rentals
            .Any(r => r.BookingNumber == bookingNumber);
    }

    public void Add(Rental rental)
    {
        _db.Rentals.Add(rental);
        _db.SaveChanges();
    }

    public void SaveChanges()
    {
        _db.SaveChanges();
    }
}