namespace CSharpV.Demo.Bank;

using System;
using MpirDotNet;

/// <summary>
/// The constants and the rules of amounts of money.
/// </summary>
public static class Money
{
    /// <summary>
    /// One cent, the smallest amount of money.
    /// </summary>
    public static readonly mpq_t Cent = new(1, 100UL);

    /// <summary>
    /// The number of cents in one unit of money.
    /// </summary>
    public static readonly mpq_t CentsPerUnit = new(100);

    /// <summary>
    /// Gets the largest integer not above a value.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The value rounded toward negative infinity.</returns>
    /// <nothrow/>
    public static mpz_t Floor(mpq_t value)
        => value.GetNumerator().Quotient(value.GetDenominator(), Rounding.TowardNegativeInfinity);

    /// <summary>
    /// Checks whether an amount is a whole number of cents.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <returns><see langword="true"/> if <paramref name="amount"/> is a whole number of cents; otherwise, <see langword="false"/>.</returns>
    /// <nothrow/>
    public static bool IsWholeCents(mpq_t amount)
        => amount * CentsPerUnit == Floor(amount * CentsPerUnit);

    /// <summary>
    /// Rounds an amount down to a whole number of cents.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The largest whole number of cents not above <paramref name="amount"/>.</returns>
    /// <precondition cref="ArgumentNullException" condition="amount is not null"><paramref name="amount"/> is not <see langword="null"/>.</precondition>
    /// <nothrow/>
    /// <postcondition condition="IsWholeCents(result)">The result is a whole number of cents.</postcondition>
    /// <postcondition condition="result &lt;= amount">The result is not above the amount.</postcondition>
    /// <postcondition condition="amount - result &lt; Cent">The result is less than a cent below the amount.</postcondition>
    public static mpq_t RoundDownToCents(mpq_t amount)
    {
        ArgumentNullException.ThrowIfNull(amount);

        return new mpq_t(Floor(amount * CentsPerUnit)) / CentsPerUnit;
    }

    /// <summary>
    /// Gets a percentage as an exact rate.
    /// </summary>
    /// <param name="value">The percentage, such as 3 for 3%.</param>
    /// <returns>The rate.</returns>
    /// <nothrow/>
    /// <postcondition condition="result * CentsPerUnit == value">The result is the percentage divided by 100.</postcondition>
    public static mpq_t Percent(long value)
    {
#if SHOW_FAILURES
        // The conversion from double is exact, but the double is not: the literal 0.01 is the nearest double, 0.01000000000000000020816681711721685..., and not 1/100.
        return (mpq_t)value * 0.01;
#else
        return new(value, 100UL);
#endif
    }
}
