namespace ConsoleApp1.Pricing;

public class Minibus : Car
{
    private int Days { get; }
    private int Kilometers { get; }

    public Minibus(
        decimal baseDailyRate,
        decimal kmRate,
        int days,
        int kilometers)
        : base(baseDailyRate, kmRate)
    {
        Days = days;
        Kilometers = kilometers;
    }

    public override decimal CalculatePrice()
    {
        return BaseDailyRate * Days * 1.7m
             + KmRate * Kilometers * 1.5m;
    }
}