namespace ConsoleApp1.Tests;
using ConsoleApp1.Models;
using ConsoleApp1.Repositories;
using ConsoleApp1.Services;
public class RentalServiceTests
{
    private const decimal BaseDailyRate = 500m;
    private const decimal KmRate = 2m;


    [Fact]
    public void RegisterRental_ValidInput_CreatesRental()
    {
        var repository = new FakeRentalRepository();

        var service = new RentalService(
            repository,
            BaseDailyRate,
            KmRate);

        DateTime before = DateTime.Now;

    
        Rental rental = service.RegisterRental(
            "200003080191",
            CarCategory.Van,
            1000);

        DateTime after = DateTime.Now;

        
        Assert.Equal(
            "200003080191",
            rental.CustomerPersonalNumber);

        Assert.Equal(
            CarCategory.Van,
            rental.CarCategory);

        Assert.Equal(
            1000,
            rental.StartKilometers);

        Assert.False(
            string.IsNullOrWhiteSpace(
                rental.BookingNumber));

        Assert.Equal(
            8,
            rental.BookingNumber.Length);

        Assert.InRange(
            rental.BookingDate,
            before,
            after);

        Assert.Same(
            rental,
            repository.GetByBookingNumber(
                rental.BookingNumber));
    }


    [Fact]
    public void RegisterRental_EmptyPersonalNumber_ThrowsArgumentException()
    {
        // Arrange
        var repository = new FakeRentalRepository();

        var service = new RentalService(
            repository,
            BaseDailyRate,
            KmRate);

        // Act + Assert
        Assert.Throws<ArgumentException>(() =>
            service.RegisterRental(
                "",
                CarCategory.Van,
                1000));
    }


    [Fact]
    public void RegisterRental_NegativeKilometers_ThrowsArgumentException()
    {
        // Arrange
        var repository = new FakeRentalRepository();

        var service = new RentalService(
            repository,
            BaseDailyRate,
            KmRate);

        // Act + Assert
        Assert.Throws<ArgumentException>(() =>
            service.RegisterRental(
                "200003080191",
                CarCategory.Van,
                -1));
    }


    [Fact]
    public void ReturnCar_UnknownBookingNumber_ThrowsInvalidOperationException()
    {
        // Arrange
        var repository = new FakeRentalRepository();

        var service = new RentalService(
            repository,
            BaseDailyRate,
            KmRate);

        // Act + Assert
        Assert.Throws<InvalidOperationException>(() =>
            service.ReturnCar(
                "UNKNOWN",
                1100));
    }


    [Fact]
    public void ReturnCar_EndKilometersLowerThanStart_ThrowsArgumentException()
    {
        // Arrange
        var repository = new FakeRentalRepository();

        repository.Add(new Rental
        {
            BookingNumber = "ABC12345",
            CustomerPersonalNumber = "200003080191",
            CarCategory = CarCategory.Van,
            BookingDate = DateTime.Now.AddHours(-1),
            StartKilometers = 1000
        });

        var service = new RentalService(
            repository,
            BaseDailyRate,
            KmRate);

        // Act + Assert
        Assert.Throws<ArgumentException>(() =>
            service.ReturnCar(
                "ABC12345",
                900));
    }


    [Fact]
    public void ReturnCar_AlreadyReturned_ThrowsInvalidOperationException()
    {
        // Arrange
        var repository = new FakeRentalRepository();

        repository.Add(new Rental
        {
            BookingNumber = "ABC12345",
            CustomerPersonalNumber = "200003080191",
            CarCategory = CarCategory.Van,
            BookingDate = DateTime.Now.AddHours(-2),
            StartKilometers = 1000,
            ReturnDate = DateTime.Now.AddHours(-1),
            EndKilometers = 1100,
            Price = 800m
        });

        var service = new RentalService(
            repository,
            BaseDailyRate,
            KmRate);

        
        Assert.Throws<InvalidOperationException>(() =>
            service.ReturnCar(
                "ABC12345",
                1200));
    }


    [Theory]
    [InlineData(CarCategory.SmallCar, 500)]
    [InlineData(CarCategory.Van, 800)]
    [InlineData(CarCategory.Minibus, 1150)]
    public void ReturnCar_CalculatesCorrectPrice(
        CarCategory category,
        int expectedPrice)
    {

        var repository = new FakeRentalRepository();

        var rental = new Rental
        {
            BookingNumber = "ABC12345",
            CustomerPersonalNumber = "200003080191",
            CarCategory = category,

            // Less than one day means the service
            // should charge minimum one day.
            BookingDate = DateTime.Now.AddHours(-1),

            StartKilometers = 1000
        };

        repository.Add(rental);

        var service = new RentalService(
            repository,
            BaseDailyRate,
            KmRate);

        // Act
        decimal price = service.ReturnCar(
            "ABC12345",
            1100);

        // Assert
        Assert.Equal(
            (decimal)expectedPrice,
            price);

        Assert.Equal(
            1100,
            rental.EndKilometers);

        Assert.NotNull(
            rental.ReturnDate);

        Assert.Equal(
            price,
            rental.Price);

        Assert.Equal(
            1,
            repository.SaveChangesCallCount);
    }


    private sealed class FakeRentalRepository
        : IRentalRepository
    {
        private readonly List<Rental> _rentals = new();

        public int SaveChangesCallCount { get; private set; }

        public bool BookingNumberExists(
            string bookingNumber)
        {
            return _rentals.Any(
                r => r.BookingNumber == bookingNumber);
        }

        public Rental? GetByBookingNumber(
            string bookingNumber)
        {
            return _rentals.FirstOrDefault(
                r => r.BookingNumber == bookingNumber);
        }

        public void Add(Rental rental)
        {
            _rentals.Add(rental);
        }

        public void SaveChanges()
        {
            SaveChangesCallCount++;
        }
    }
}
