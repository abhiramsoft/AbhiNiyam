namespace AbhiRam.ERP.Domain.Common;

public static class Currency
{
    public const string INR = "INR";
    public const string USD = "USD";
    public static readonly string[] Supported = [INR, USD];
}

/// <summary>Conversion rule: every foreign amount keeps its original value, rate and rate date.</summary>
public static class FxMath
{
    public static decimal ToBase(decimal amount, string currency, string baseCurrency, decimal rate)
    {
        if (string.Equals(currency, baseCurrency, StringComparison.OrdinalIgnoreCase)) return amount;
        if (rate <= 0) throw new BusinessRuleException($"An exchange rate is required to convert {currency} to {baseCurrency}.");
        return Math.Round(amount * rate, 2, MidpointRounding.AwayFromZero);
    }
}
