namespace ConsoleApp1.Pricing;

public class Van : Car
{
    private int Days { get; }
    private int Kilometers { get; }

    public Van(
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
        return BaseDailyRate * Days * 1.2m
             + KmRate * Kilometers;
    }
}