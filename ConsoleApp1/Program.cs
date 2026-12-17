using ConsoleApp1.Infrastructure;
using ConsoleApp1.Models;
using ConsoleApp1.Repositories;
using ConsoleApp1.Services;

using var db = new RentalDbContext();

IRentalRepository repository =
    new EfRentalRepository(db);

const decimal baseDailyRate = 500m;
const decimal kmRate = 2m;

var rentalService =
    new RentalService(
        repository,
        baseDailyRate,
        kmRate);

bool running = true;

while (running)
{
    Console.WriteLine("1. Register rental");
    Console.WriteLine("2. Return car");
    Console.WriteLine("3. Exit");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            RegisterRental(rentalService);
            break;

        case "2":
            ReturnRental(rentalService);
            break;

        case "3":
            running = false;
            break;
    }
}

static void RegisterRental(RentalService service)
{
    Console.Write("Customer personal number: ");
    string personalNumber = Console.ReadLine() ?? "";

    Console.WriteLine("Choose car category:");
    Console.WriteLine("1. Small car");
    Console.WriteLine("2. Van");
    Console.WriteLine("3. Minibus");

    string? categoryChoice = Console.ReadLine();

    CarCategory category;

    switch (categoryChoice)
    {
        case "1":
            category = CarCategory.SmallCar;
            break;

        case "2":
            category = CarCategory.Van;
            break;

        case "3":
            category = CarCategory.Minibus;
            break;

        default:
            Console.WriteLine("Invalid category.");
            return;
    }

    Console.Write("Current kilometers: ");

    if (!int.TryParse(Console.ReadLine(), out int kilometers))
    {
        Console.WriteLine("Invalid kilometer value.");
        return;
    }

    try
    {
        Rental rental =
            service.RegisterRental(
                personalNumber,
                category,
                kilometers);

        Console.WriteLine("Rental registered!");
        Console.WriteLine(
            $"Booking number: {rental.BookingNumber}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
    }
}


static void ReturnRental(RentalService service)
{
    Console.Write("Booking number: ");

    string bookingNumber =
        Console.ReadLine()?.Trim().ToUpper() ?? "";

    Console.Write("Current kilometers: ");

    if (!int.TryParse(
        Console.ReadLine(),
        out int endKilometers))
    {
        Console.WriteLine("Invalid kilometer value.");
        return;
    }

    try
    {
        decimal price =
            service.ReturnCar(
                bookingNumber,
                endKilometers);

        Console.WriteLine("Car returned!");
        Console.WriteLine(
            $"Price: {price:F2} SEK");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine(ex.Message);
    }
}