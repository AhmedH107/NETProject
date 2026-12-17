namespace ConsoleApp1.Models;
public class Rental
{
    public int Id { get; set; }

    public string BookingNumber { get; set; } = "";
    public string CustomerPersonalNumber { get; set; } = "";
    public CarCategory CarCategory { get; set; }

    public DateTime BookingDate { get; set; }

    public int StartKilometers { get; set; }
    public DateTime? ReturnDate { get; set; }
    public int? EndKilometers { get; set; }
    public decimal? Price { get; set; }
}