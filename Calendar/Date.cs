namespace CSharpV.Demo.Calendar;

using System;

/// <summary>
/// A date of the Gregorian calendar, from January 1 of year 1 to December 31 of year 9999.
/// </summary>
/// <invariant condition="IsValid(Year, Month, Day)">The date is valid.</invariant>
public sealed partial class Date
{
    /// <summary>
    /// The first supported date, January 1 of <see cref="MinYear"/>.
    /// </summary>
    public static readonly Date MinValue = new(MinYear, 1, 1);

    /// <summary>
    /// The last supported date, December 31 of <see cref="MaxYear"/>.
    /// </summary>
    public static readonly Date MaxValue = new(MaxYear, 12, 31);

    /// <summary>
    /// Initializes a new instance of the <see cref="Date"/> class.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <param name="day">The day.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="year &gt;= MinYear &amp;&amp; year &lt;= MaxYear"><paramref name="year"/> is a supported year.</precondition>
    /// <precondition cref="ArgumentOutOfRangeException" condition="month &gt;= 1 &amp;&amp; month &lt;= 12"><paramref name="month"/> is a valid month.</precondition>
    /// <precondition cref="ArgumentOutOfRangeException" condition="IsValid(year, month, day)">The date is valid.</precondition>
    /// <nothrow/>
    /// <postcondition condition="Year == year &amp;&amp; Month == month &amp;&amp; Day == day">The date is initialized.</postcondition>
    public Date(int year, int month, int day)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(year, MinYear);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(year, MaxYear);
        ArgumentOutOfRangeException.ThrowIfLessThan(month, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(month, 12);

        if (!IsValid(year, month, day))
            throw new ArgumentOutOfRangeException(nameof(day));

        Year = year;
        Month = month;
        Day = day;
    }

    /// <summary>
    /// Gets the year.
    /// </summary>
    /// <nothrow/>
    public int Year { get; }

    /// <summary>
    /// Gets the month.
    /// </summary>
    /// <nothrow/>
    public int Month { get; }

    /// <summary>
    /// Gets the day.
    /// </summary>
    /// <nothrow/>
    public int Day { get; }

    /// <summary>
    /// Gets a value indicating whether the date is the last day of its month.
    /// </summary>
    /// <nothrow/>
    public bool IsLastDayOfMonth => Day == MonthLength(Year, Month);

    /// <summary>
    /// Checks whether the date is before another date.
    /// </summary>
    /// <param name="other">The other date, not <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the date is before <paramref name="other"/>; otherwise, <see langword="false"/>.</returns>
    /// <nothrow/>
    public bool IsBefore(Date other)
        => Year < other.Year || (Year == other.Year && (Month < other.Month || (Month == other.Month && Day < other.Day)));

    /// <summary>
    /// Checks whether the date is the same day as another date.
    /// </summary>
    /// <param name="other">The other date, not <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if both dates are the same day; otherwise, <see langword="false"/>.</returns>
    /// <nothrow/>
    public bool IsSameDay(Date other)
        => Year == other.Year && Month == other.Month && Day == other.Day;

    /// <summary>
    /// Gets the day after a date.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <returns>The next day.</returns>
    /// <precondition cref="ArgumentNullException" condition="date is not null"><paramref name="date"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentOutOfRangeException" condition="date.IsBefore(MaxValue)"><paramref name="date"/> is before the last supported date.</precondition>
    /// <nothrow/>
    /// <postcondition condition="date.IsLastDayOfMonth || (result.Year == date.Year &amp;&amp; result.Month == date.Month &amp;&amp; result.Day == date.Day + 1)">Within a month, the next day.</postcondition>
    /// <postcondition condition="!date.IsLastDayOfMonth || date.Month == 12 || (result.Year == date.Year &amp;&amp; result.Month == date.Month + 1 &amp;&amp; result.Day == 1)">At the end of a month, the first day of the next month.</postcondition>
    /// <postcondition condition="!date.IsLastDayOfMonth || date.Month != 12 || (result.Year == date.Year + 1 &amp;&amp; result.Month == 1 &amp;&amp; result.Day == 1)">At the end of a year, January 1 of the next year.</postcondition>
    /// <postcondition condition="date.IsBefore(result)">The result is after <paramref name="date"/>.</postcondition>
    public static Date NextDay(Date date)
    {
        ArgumentNullException.ThrowIfNull(date);

        if (!date.IsBefore(MaxValue))
            throw new ArgumentOutOfRangeException(nameof(date));

        if (!date.IsLastDayOfMonth)
            return new(date.Year, date.Month, date.Day + 1);

#if SHOW_FAILURES
        // This forgets December: on December 31, the month 13 doesn't meet the precondition of the constructor.
        return new(date.Year, date.Month + 1, 1);
#else
        if (date.Month < 12)
            return new(date.Year, date.Month + 1, 1);

        return new(date.Year + 1, 1, 1);
#endif
    }

    /// <summary>
    /// Gets the day before a date.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <returns>The previous day.</returns>
    /// <precondition cref="ArgumentNullException" condition="date is not null"><paramref name="date"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentOutOfRangeException" condition="MinValue.IsBefore(date)"><paramref name="date"/> is after the first supported date.</precondition>
    /// <nothrow/>
    /// <postcondition condition="date.Day == 1 || (result.Year == date.Year &amp;&amp; result.Month == date.Month &amp;&amp; result.Day == date.Day - 1)">Within a month, the previous day.</postcondition>
    /// <postcondition condition="date.Day != 1 || date.Month == 1 || (result.Year == date.Year &amp;&amp; result.Month == date.Month - 1 &amp;&amp; result.IsLastDayOfMonth)">At the start of a month, the last day of the previous month.</postcondition>
    /// <postcondition condition="date.Day != 1 || date.Month != 1 || (result.Year == date.Year - 1 &amp;&amp; result.Month == 12 &amp;&amp; result.Day == 31)">At the start of a year, December 31 of the previous year.</postcondition>
    /// <postcondition condition="result.IsBefore(date)">The result is before <paramref name="date"/>.</postcondition>
    public static Date PreviousDay(Date date)
    {
        ArgumentNullException.ThrowIfNull(date);

        if (!MinValue.IsBefore(date))
            throw new ArgumentOutOfRangeException(nameof(date));

        if (date.Day > 1)
            return new(date.Year, date.Month, date.Day - 1);

#if SHOW_FAILURES
        // This assumes that every month has 31 days: on May 1, April 31 doesn't meet the precondition IsValid of the constructor.
        return new(date.Year, date.Month - 1, 31);
#else
        if (date.Month > 1)
            return new(date.Year, date.Month - 1, DaysInMonth(date.Year, date.Month - 1));

        return new(date.Year - 1, 12, 31);
#endif
    }
}
