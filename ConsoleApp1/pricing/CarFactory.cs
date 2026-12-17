using ConsoleApp1.Models;

namespace ConsoleApp1.Pricing;

public static class CarFactory
{
    public static Car Create(
        CarCategory category,
        decimal baseDailyRate,
        decimal kmRate,
        int days,
        int kilometers)
    {
        return category switch
        {
            CarCategory.SmallCar =>
                new SmallCar(
                    baseDailyRate,
                    kmRate,
                    days),

            CarCategory.Van =>
                new Van(
                    baseDailyRate,
                    kmRate,
                    days,
                    kilometers),

            CarCategory.Minibus =>
                new Minibus(
                    baseDailyRate,
                    kmRate,
                    days,
                    kilometers),

            _ => throw new InvalidOperationException(
                "Unknown car category.")
        };
    }
}