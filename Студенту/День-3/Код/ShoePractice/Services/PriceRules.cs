namespace ShoePractice.Services;
public static class PriceRules
{
    public static decimal Calculate(decimal price, bool orderedLastMonth)
    {
        if (price < 0) throw new ArgumentOutOfRangeException(nameof(price));
        return decimal.Round(orderedLastMonth ? price : price * 0.75m, 2, MidpointRounding.AwayFromZero);
    }
}
