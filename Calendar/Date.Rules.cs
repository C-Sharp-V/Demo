namespace CSharpV.Demo.Calendar;

using System;

public sealed partial class Date
{
    /// <summary>
    /// The first supported year.
    /// </summary>
    public const int MinYear = 1;

    /// <summary>
    /// The last supported year.
    /// </summary>
    public const int MaxYear = 9999;

    /// <summary>
    /// Checks whether a year, a month and a day form a valid date.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <param name="day">The day.</param>
    /// <returns><see langword="true"/> if the date is valid; otherwise, <see langword="false"/>.</returns>
    /// <nothrow/>
    public static bool IsValid(int year, int month, int day)
        => year >= MinYear && year <= MaxYear && month >= 1 && month <= 12 && day >= 1 && day <= MonthLength(year, month);

    /// <summary>
    /// Checks whether a year is a leap year.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <returns><see langword="true"/> if February 29 exists in <paramref name="year"/>; otherwise, <see langword="false"/>.</returns>
    /// <precondition cref="ArgumentOutOfRangeException" condition="year &gt;= MinYear &amp;&amp; year &lt;= MaxYear"><paramref name="year"/> is a supported year.</precondition>
    /// <nothrow/>
    /// <postcondition condition="result == IsValid(year, 2, 29)">A leap year is a year in which February 29 exists.</postcondition>
    public static bool IsLeapYear(int year)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(year, MinYear);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(year, MaxYear);

        return IsLeap(year);
    }

    /// <summary>
    /// Gets the number of days of a month.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <returns>The number of days of the month.</returns>
    /// <precondition cref="ArgumentOutOfRangeException" condition="year &gt;= MinYear &amp;&amp; year &lt;= MaxYear"><paramref name="year"/> is a supported year.</precondition>
    /// <precondition cref="ArgumentOutOfRangeException" condition="month &gt;= 1 &amp;&amp; month &lt;= 12"><paramref name="month"/> is a valid month.</precondition>
    /// <nothrow/>
    /// <postcondition condition="result &gt;= 28 &amp;&amp; result &lt;= 31">A month has between 28 and 31 days.</postcondition>
    /// <postcondition condition="IsValid(year, month, result)">The last day of the month is valid.</postcondition>
    /// <postcondition condition="!IsValid(year, month, result + 1)">The day after the last day of the month is not valid.</postcondition>
    public static int DaysInMonth(int year, int month)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(year, MinYear);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(year, MaxYear);
        ArgumentOutOfRangeException.ThrowIfLessThan(month, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(month, 12);

        return MonthLength(year, month);
    }

    // A pure method cannot contain a switch expression, so this uses conditional operators. The result doesn't matter for a month out of range.
    private static int MonthLength(int year, int month)
        => month == 2
            ? (IsLeap(year) ? 29 : 28)
            : (month == 4 || month == 6 || month == 9 || month == 11 ? 30 : 31);

    // The remainder is computed on the unsigned value, since C# and Dafny disagree on the sign of the remainder of a negative value.
    // The test year > 0, evaluated first, guarantees that the conversion to uint doesn't overflow.
    private static bool IsLeap(int year)
        => year > 0 && (uint)year % 4 == 0 && ((uint)year % 100 != 0 || (uint)year % 400 == 0);
}
