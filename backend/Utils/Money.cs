namespace HomeExpenseManager.Api.Utils;

public static class Money
{
    private const decimal CentsPerUnit = 100m;

    public static long ToCents(decimal amount)
    {
        if (HasMoreThanTwoDecimalPlaces(amount))
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "O valor deve possuir no máximo duas casas decimais.");
        }

        // Os valores são validados antes da persistência; o arredondamento só protege limites da multiplicação decimal.
        return checked(decimal.ToInt64(decimal.Round(amount * CentsPerUnit, 0, MidpointRounding.AwayFromZero)));
    }

    public static decimal FromCents(long cents)
    {
        return cents / CentsPerUnit;
    }

    public static bool HasMoreThanTwoDecimalPlaces(decimal value)
    {
        var bits = decimal.GetBits(decimal.Abs(value));
        var scale = (bits[3] >> 16) & 0x7F;

        if (scale <= 2)
        {
            return false;
        }

        return value != decimal.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}
