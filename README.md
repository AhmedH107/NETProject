# NETProject — Car Rental Management

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Console%20App-239120?logo=csharp&logoColor=white)
![EF Core](https://img.shields.io/badge/Entity%20Framework%20Core-10.0-512BD4)
![Tests](https://img.shields.io/badge/Tests-xUnit-blue)

A **car-rental management console application** built with **C# and .NET 10**. It lets rental staff register new rentals, record vehicle returns, and calculate the final rental price based on vehicle category, rental duration, and distance driven.

The project separates business rules from database access using a **service layer**, a **repository interface**, and **Entity Framework Core** with **SQL Server**.

## Features

- **Register a rental:** capture a customer's personal number, vehicle category, and starting odometer reading.
- **Generate booking references:** assign a unique, eight-character booking number.
- **Return a vehicle:** find an active booking, enter the final odometer reading, and close the rental.
- **Calculate prices:** apply category-specific daily and distance rates, with a minimum charge of one rental day.
- **Persist rental records:** store bookings, dates, odometer readings, and prices in SQL Server through EF Core.
- **Validate input:** reject empty personal numbers, negative mileage, invalid returns, unknown bookings, and duplicate returns.
- **Unit-test business logic:** use xUnit and an in-memory fake repository to test the rental service independently of SQL Server.

## Tech stack

| Area | Technology |
| --- | --- |
| Language | C# |
| Runtime | .NET 10 |
| Interface | Interactive console menu |
| Data access | Entity Framework Core 10 |
| Database | Microsoft SQL Server |
| Tests | xUnit, Microsoft.NET.Test.Sdk, coverlet |
| Development | Visual Studio / VS Code / .NET CLI |

## Pricing

The default base daily rate is **500 SEK**, and the base distance rate is **2 SEK/km**, as configured in `Program.cs`.

| Vehicle | Price formula |
| --- | --- |
| Small car | `500 × days` |
| Van | `600 × days + 2 × kilometers driven` |
| Minibus | `850 × days + 3 × kilometers driven` |

Rental days are rounded **up** to the next whole day, with a **minimum of one day**. The distance driven is the final odometer reading minus the starting reading.

**Example:** For a one-day rental covering 100 km, the price is **500 SEK** for a small car, **800 SEK** for a van, or **1,150 SEK** for a minibus.

> Rates are currently defined in the console application's startup code; the formulas are implemented in the individual vehicle pricing classes.

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- A running **Microsoft SQL Server** instance (local installation or Docker)
- Git to clone the repository
- For applying migrations: the `dotnet-ef` CLI tool compatible with EF Core 10

### 1. Clone the project

```bash
git clone https://github.com/AhmedH107/NETProject.git
cd NETProject
```

### 2. Configure SQL Server

The current database context is at `ConsoleApp1/Infrastructures/RenntalDBContext.cs`.

It is configured to connect to a SQL Server instance at `localhost:1433` and use a database named `CarRental`. Make sure SQL Server is running and update the connection settings to match **your own local environment**.

> **Security note:** The current code contains a hardcoded SQL Server login and password. Replace these development credentials and move secrets into a secure configuration mechanism (such as environment variables or .NET user secrets) before sharing or deploying the application. Do not commit real credentials or customer information.

### 3. Restore dependencies and create the database

From the repository root:

```bash
dotnet restore ConsoleApp1/ConsoleApp1.csproj
dotnet ef database update --project ConsoleApp1/ConsoleApp1.csproj
```

If `dotnet ef` is unavailable, install the matching [EF Core CLI tool](https://learn.microsoft.com/ef/core/cli/dotnet) first. The repository already contains an initial migration that creates the `Rentals` table.

### 4. Run the application

```bash
dotnet run --project ConsoleApp1/ConsoleApp1.csproj
```

The program displays an interactive menu:

```text
1. Register rental
2. Return car
3. Exit
```

To register a rental, select a car category and enter the customer's personal number and starting kilometers. **Save the generated booking number**: you will need it to process the return.

To return a car, enter its booking number and final kilometers. The application calculates the price and displays it in **SEK**.

## Run tests

The test project uses xUnit and does **not** require a live SQL Server instance because its service tests use a fake repository.

```bash
dotnet test ConsoleApp1.Tests/ConsoleApp1.Tests.csproj
```

Tests cover rental registration, invalid input, unknown and previously returned bookings, odometer validation, pricing for all three vehicle categories, and saving completed returns.

## Project structure

```text
NETProject/
├── ConsoleApp1/
│   ├── Program.cs                    # Console menu and application setup
│   ├── Models/                       # Rental model and car categories
│   ├── Services/                     # Rental registration and return logic
│   ├── pricing/                      # Car pricing models and factory
│   ├── Repositories/                 # Rental repository contract
│   ├── Infrastructures/              # EF Core repository and DbContext
│   └── Migrations/                   # EF Core database migration
├── ConsoleApp1.Tests/
│   └── RentalServiceTests.cs         # xUnit service tests
├── ConsoleApp1.slnx                  # Application solution
└── good2know.txt                    # Development notes
```

### How it works

```text
Console UI (Program.cs)
         |
         v
   RentalService
     /       \
    v         v
CarFactory   IRentalRepository
    |               |
    v               v
Car pricing    EfRentalRepository
                    |
                    v
               EF Core / SQL Server
```

The **repository interface** makes it possible to test the business rules without a real database, while the **car factory** selects the correct pricing implementation for each vehicle category.

## Possible improvements

- Move database credentials out of source code and use environment-specific configuration.
- Add a `.gitignore` and remove tracked `bin/` and `obj/` build output from version control.
- Expand tests for boundary conditions and longer rental periods.
- Add more helpful menu feedback and error handling.
- Make rates configurable instead of fixed in `Program.cs`.

## Author

Created by [AhmedH107](https://github.com/AhmedH107) as a C#/.NET application demonstrating object-oriented design, repository-based persistence, business rules, and unit testing.
