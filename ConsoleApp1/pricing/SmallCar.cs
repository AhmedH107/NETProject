namespace ConsoleApp1.Pricing;

public class SmallCar : Car
{
    private int Days { get; }

    public SmallCar(
        decimal baseDailyRate,
        decimal kmRate,
        int days)
        : base(baseDailyRate, kmRate)
    {
        Days = days;
    }

    public override decimal CalculatePrice()
    {
        return BaseDailyRate * Days;
    }
}