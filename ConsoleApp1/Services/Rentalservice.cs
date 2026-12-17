using System.Numerics;
using ConsoleApp1.Models;
using ConsoleApp1.Pricing;
using ConsoleApp1.Repositories;

namespace ConsoleApp1.Services;

public class RentalService
{
    private readonly IRentalRepository _repository;
    private readonly decimal _baseDailyRate;
    private readonly decimal _kmRate;

    public RentalService(
        IRentalRepository repository,
        decimal baseDailyRate,
        decimal kmRate)
    {
        _repository = repository;
        _baseDailyRate = baseDailyRate;
        _kmRate = kmRate;
    }

    public Rental RegisterRental(
        string personalNumber,
        CarCategory category,
        int startKilometers)
    {
        if (string.IsNullOrWhiteSpace(personalNumber))
        {
            throw new ArgumentException(
                "Personal number cannot be empty.");
        }

        if (startKilometers < 0)
        {
            throw new ArgumentException(
                "Kilometers cannot be negative.");
        }

        string bookingNumber;

        do
        {
            bookingNumber = Guid.NewGuid()
                .ToString("N")
                .Substring(0, 8)
                .ToUpper();
        }
        while (_repository.BookingNumberExists(bookingNumber));

        var rental = new Rental
        {
            BookingNumber = bookingNumber,
            CustomerPersonalNumber = personalNumber,
            CarCategory = category,
            BookingDate = DateTime.Now,
            StartKilometers = startKilometers
        };

        _repository.Add(rental);

        return rental;
    }

    public decimal ReturnCar(
        string bookingNumber,
        int endKilometers)
    {
        if (string.IsNullOrWhiteSpace(bookingNumber))
        {
            throw new ArgumentException(
                "Booking number cannot be empty.");
        }

        Rental? rental =
            _repository.GetByBookingNumber(bookingNumber);

        if (rental == null)
        {
            throw new InvalidOperationException(
                "Rental could not be found.");
        }

        if (rental.ReturnDate != null)
        {
            throw new InvalidOperationException(
                "Car has already been returned.");
        }

        if (endKilometers < rental.StartKilometers)
        {
            throw new ArgumentException(
                "End kilometers cannot be lower than start kilometers.");
        }

        DateTime returnDate = DateTime.Now;

        int days = Math.Max(
            1,
            (int)Math.Ceiling(
                (returnDate - rental.BookingDate).TotalDays));

        int kilometersDriven =
            endKilometers - rental.StartKilometers;

        Car car = CarFactory.Create(
            rental.CarCategory,
            _baseDailyRate,
            _kmRate,
            days,
            kilometersDriven);

        decimal price = car.CalculatePrice();

        rental.ReturnDate = returnDate;
        rental.EndKilometers = endKilometers;
        rental.Price = price;

        _repository.SaveChanges();

        return price;
    }
}