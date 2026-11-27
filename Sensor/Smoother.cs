namespace CSharpV.Demo.Sensor;

using System;

/// <summary>
/// An exponential moving average of the values of a sensor. Each update returns a new instance.
/// </summary>
/// <invariant condition="double.IsFinite(Value) &amp;&amp; Alpha &gt; 0 &amp;&amp; Alpha &lt;= 1">The value is finite, and the smoothing factor is in the range (0, 1].</invariant>
public sealed class Smoother
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Smoother"/> class.
    /// </summary>
    /// <param name="value">The initial value.</param>
    /// <param name="alpha">The smoothing factor, the weight of a new sample.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="double.IsFinite(value)"><paramref name="value"/> is finite.</precondition>
    /// <precondition cref="ArgumentOutOfRangeException" condition="alpha &gt; 0 &amp;&amp; alpha &lt;= 1"><paramref name="alpha"/> is in the range (0, 1].</precondition>
    /// <nothrow/>
    /// <postcondition condition="Value == value &amp;&amp; Alpha == alpha">The smoother is initialized.</postcondition>
    public Smoother(double value, double alpha)
    {
        if (!double.IsFinite(value))
            throw new ArgumentOutOfRangeException(nameof(value));

        // The negation of the whole condition also rejects NaN, for which both comparisons are false.
        if (!(alpha > 0 && alpha <= 1))
            throw new ArgumentOutOfRangeException(nameof(alpha));

        Value = value;
        Alpha = alpha;
    }

    /// <summary>
    /// Gets the current value of the average.
    /// </summary>
    /// <nothrow/>
    public double Value { get; }

    /// <summary>
    /// Gets the smoothing factor.
    /// </summary>
    /// <nothrow/>
    public double Alpha { get; }

    /// <summary>
    /// Adds a sample to the average.
    /// </summary>
    /// <param name="sample">The sample.</param>
    /// <returns>A smoother with the updated value and the same smoothing factor.</returns>
    /// <precondition cref="ArgumentOutOfRangeException" condition="double.IsFinite(sample)"><paramref name="sample"/> is finite.</precondition>
    /// <nothrow/>
    /// <postcondition condition="Math.Min(Value, sample) &lt;= result.Value &amp;&amp; result.Value &lt;= Math.Max(Value, sample)">The new value is between the previous value and the sample.</postcondition>
    /// <postcondition condition="result.Alpha == Alpha">The smoothing factor is unchanged.</postcondition>
    public Smoother Update(double sample)
    {
        if (!double.IsFinite(sample))
            throw new ArgumentOutOfRangeException(nameof(sample));

        double Next = Value + (Alpha * (sample - Value));

#if SHOW_FAILURES
        // The formula is between Value and sample for real numbers, not for doubles: with Value = 6652060064760840, sample = 6514.287936383058 and Alpha = 1, rounding gives 6514, below both, and with Value = -double.MaxValue and sample = double.MaxValue, the difference overflows to an infinity.
        return new(Next, Alpha);
#else
        double Low = Math.Min(Value, sample);
        double High = Math.Max(Value, sample);

        return new(Math.Min(Math.Max(Next, Low), High), Alpha);
#endif
    }
}
