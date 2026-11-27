namespace CSharpV.Demo.Sensor;

using System;

/// <summary>
/// The valid range of the values of a sensor.
/// </summary>
/// <invariant condition="double.IsFinite(Minimum) &amp;&amp; double.IsFinite(Maximum) &amp;&amp; Minimum &lt; Maximum">The bounds are finite, and the minimum is less than the maximum.</invariant>
public sealed class SensorRange
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SensorRange"/> class.
    /// </summary>
    /// <param name="minimum">The minimum valid value.</param>
    /// <param name="maximum">The maximum valid value.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="double.IsFinite(minimum)"><paramref name="minimum"/> is finite.</precondition>
    /// <precondition cref="ArgumentOutOfRangeException" condition="double.IsFinite(maximum)"><paramref name="maximum"/> is finite.</precondition>
    /// <precondition cref="ArgumentException" condition="minimum &lt; maximum"><paramref name="minimum"/> is less than <paramref name="maximum"/>.</precondition>
    /// <nothrow/>
    /// <postcondition condition="Minimum == minimum &amp;&amp; Maximum == maximum">The range is initialized.</postcondition>
    public SensorRange(double minimum, double maximum)
    {
        if (!double.IsFinite(minimum))
            throw new ArgumentOutOfRangeException(nameof(minimum));

        if (!double.IsFinite(maximum))
            throw new ArgumentOutOfRangeException(nameof(maximum));

        if (minimum >= maximum)
            throw new ArgumentException("The minimum is not less than the maximum.", nameof(minimum));

        Minimum = minimum;
        Maximum = maximum;
    }

    /// <summary>
    /// Gets the minimum valid value.
    /// </summary>
    /// <nothrow/>
    public double Minimum { get; }

    /// <summary>
    /// Gets the maximum valid value.
    /// </summary>
    /// <nothrow/>
    public double Maximum { get; }

    /// <summary>
    /// Checks whether a value is within the range.
    /// </summary>
    /// <param name="value">The value, which can be NaN or an infinity.</param>
    /// <returns><see langword="true"/> if <paramref name="value"/> is within the range; otherwise, <see langword="false"/>, including for NaN.</returns>
    /// <nothrow/>
    /// <postcondition condition="result == (Minimum &lt;= value &amp;&amp; value &lt;= Maximum)">The result tells whether the value is between the bounds.</postcondition>
    public bool Contains(double value)
        => Minimum <= value && value <= Maximum;

#if SHOW_FAILURES
    /// <summary>
    /// Gets the value of the range nearest to a value.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The value if it is within the range; otherwise, the nearest bound.</returns>
    /// <nothrow/>
    /// <postcondition condition="Minimum &lt;= result &amp;&amp; result &lt;= Maximum">The result is within the range.</postcondition>
    /// <postcondition condition="!(Minimum &lt;= value &amp;&amp; value &lt;= Maximum) || result == value">A value within the range is unchanged.</postcondition>
    public double Clamp(double value)
    {
        // This accepts NaN: Math.Max(double.NaN, Minimum) is NaN, so the result is NaN, which is not within the range.
        return Math.Min(Math.Max(value, Minimum), Maximum);
    }
#else
    /// <summary>
    /// Gets the value of the range nearest to a value.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The value if it is within the range; otherwise, the nearest bound.</returns>
    /// <precondition cref="ArgumentException" condition="!double.IsNaN(value)"><paramref name="value"/> is not NaN.</precondition>
    /// <nothrow/>
    /// <postcondition condition="Minimum &lt;= result &amp;&amp; result &lt;= Maximum">The result is within the range.</postcondition>
    /// <postcondition condition="!(Minimum &lt;= value &amp;&amp; value &lt;= Maximum) || result == value">A value within the range is unchanged.</postcondition>
    public double Clamp(double value)
    {
        if (double.IsNaN(value))
            throw new ArgumentException("The value is NaN.", nameof(value));

        return Math.Min(Math.Max(value, Minimum), Maximum);
    }
#endif
}
