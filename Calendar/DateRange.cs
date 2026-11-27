namespace CSharpV.Demo.Calendar;

using System;

/// <summary>
/// A range of dates, both included.
/// </summary>
/// <invariant condition="!End.IsBefore(Start)">The range doesn't end before it starts.</invariant>
public sealed class DateRange
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DateRange"/> class.
    /// </summary>
    /// <param name="start">The first date of the range.</param>
    /// <param name="end">The last date of the range.</param>
    /// <precondition cref="ArgumentNullException" condition="start is not null"><paramref name="start"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentNullException" condition="end is not null"><paramref name="end"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentException" condition="!end.IsBefore(start)"><paramref name="end"/> is not before <paramref name="start"/>.</precondition>
    /// <nothrow/>
    /// <postcondition condition="Start == start &amp;&amp; End == end">The range is initialized.</postcondition>
    public DateRange(Date start, Date end)
    {
        ArgumentNullException.ThrowIfNull(start);
        ArgumentNullException.ThrowIfNull(end);

        if (end.IsBefore(start))
            throw new ArgumentException("The range ends before it starts.", nameof(end));

        Start = start;
        End = end;
    }

    /// <summary>
    /// Gets the first date of the range.
    /// </summary>
    /// <nothrow/>
    public Date Start { get; }

    /// <summary>
    /// Gets the last date of the range.
    /// </summary>
    /// <nothrow/>
    public Date End { get; }

    /// <summary>
    /// Checks whether the range contains a date.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <returns><see langword="true"/> if the range contains <paramref name="date"/>; otherwise, <see langword="false"/>.</returns>
    /// <precondition cref="ArgumentNullException" condition="date is not null"><paramref name="date"/> is not <see langword="null"/>.</precondition>
    /// <nothrow/>
    /// <postcondition condition="result == (!date.IsBefore(Start) &amp;&amp; !End.IsBefore(date))">The date is within the range.</postcondition>
    public bool Contains(Date date)
    {
        ArgumentNullException.ThrowIfNull(date);

        return !date.IsBefore(Start) && !End.IsBefore(date);
    }

    /// <summary>
    /// Checks whether the range overlaps another range.
    /// </summary>
    /// <param name="other">The other range.</param>
    /// <returns><see langword="true"/> if both ranges have at least one date in common; otherwise, <see langword="false"/>.</returns>
    /// <precondition cref="ArgumentNullException" condition="other is not null"><paramref name="other"/> is not <see langword="null"/>.</precondition>
    /// <nothrow/>
    /// <postcondition condition="result == (!other.End.IsBefore(Start) &amp;&amp; !End.IsBefore(other.Start))">The ranges have a date in common.</postcondition>
    public bool Overlaps(DateRange other)
    {
        ArgumentNullException.ThrowIfNull(other);

        return !other.End.IsBefore(Start) && !End.IsBefore(other.Start);
    }

#if SHOW_FAILURES
    // This variant has no bound on the end of the range: when the range ends on December 31 of year 9999, the precondition of NextDay doesn't hold.

    /// <summary>
    /// Extends a range by one day.
    /// </summary>
    /// <param name="range">The range.</param>
    /// <returns>The extended range.</returns>
    /// <precondition cref="ArgumentNullException" condition="range is not null"><paramref name="range"/> is not <see langword="null"/>.</precondition>
    /// <nothrow/>
    /// <postcondition condition="result.Start == range.Start &amp;&amp; range.End.IsBefore(result.End)">The range starts on the same day and ends later.</postcondition>
    public static DateRange ExtendToNextDay(DateRange range)
    {
        ArgumentNullException.ThrowIfNull(range);

        return new(range.Start, Date.NextDay(range.End));
    }
#else
    /// <summary>
    /// Extends a range by one day.
    /// </summary>
    /// <param name="range">The range.</param>
    /// <returns>The extended range.</returns>
    /// <precondition cref="ArgumentNullException" condition="range is not null"><paramref name="range"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentOutOfRangeException" condition="range.End.IsBefore(Date.MaxValue)"><paramref name="range"/> ends before the last supported date.</precondition>
    /// <nothrow/>
    /// <postcondition condition="result.Start == range.Start &amp;&amp; range.End.IsBefore(result.End)">The range starts on the same day and ends later.</postcondition>
    public static DateRange ExtendToNextDay(DateRange range)
    {
        ArgumentNullException.ThrowIfNull(range);

        if (!range.End.IsBefore(Date.MaxValue))
            throw new ArgumentOutOfRangeException(nameof(range));

        return new(range.Start, Date.NextDay(range.End));
    }
#endif
}
