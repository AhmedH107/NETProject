using ConsoleApp1.Models;

namespace ConsoleApp1.Repositories;

public interface IRentalRepository
{
    bool BookingNumberExists(string bookingNumber);
    Rental? GetByBookingNumber(string bookingNumber);
    void Add(Rental rental);
    void SaveChanges();
}