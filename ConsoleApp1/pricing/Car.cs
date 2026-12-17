namespace ConsoleApp1.Pricing;

public abstract class Car
{
    protected decimal BaseDailyRate { get; }
    protected decimal KmRate { get; }

    protected Car(decimal baseDailyRate, decimal kmRate)
    {
        BaseDailyRate = baseDailyRate;
        KmRate = kmRate;
    }

    public abstract decimal CalculatePrice();
}