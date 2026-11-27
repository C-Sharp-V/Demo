namespace CSharpV.Demo.Sensor;

using System;

/// <summary>
/// The conversion of a raw sensor value to a physical value, with a gain and an offset.
/// </summary>
/// <invariant condition="double.IsFinite(Gain) &amp;&amp; double.IsFinite(Offset)">The gain and the offset are finite.</invariant>
public sealed class Calibration
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Calibration"/> class.
    /// </summary>
    /// <param name="gain">The gain.</param>
    /// <param name="offset">The offset.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="double.IsFinite(gain)"><paramref name="gain"/> is finite.</precondition>
    /// <precondition cref="ArgumentOutOfRangeException" condition="double.IsFinite(offset)"><paramref name="offset"/> is finite.</precondition>
    /// <nothrow/>
    /// <postcondition condition="Gain == gain &amp;&amp; Offset == offset">The calibration is initialized.</postcondition>
    public Calibration(double gain, double offset)
    {
        if (!double.IsFinite(gain))
            throw new ArgumentOutOfRangeException(nameof(gain));

        if (!double.IsFinite(offset))
            throw new ArgumentOutOfRangeException(nameof(offset));

        Gain = gain;
        Offset = offset;
    }

    /// <summary>
    /// Gets the gain.
    /// </summary>
    /// <nothrow/>
    public double Gain { get; }

    /// <summary>
    /// Gets the offset.
    /// </summary>
    /// <nothrow/>
    public double Offset { get; }

#if SHOW_FAILURES
    /// <summary>
    /// Converts a raw value to a physical value.
    /// </summary>
    /// <param name="raw">The raw value.</param>
    /// <returns>The physical value.</returns>
    /// <precondition cref="ArgumentOutOfRangeException" condition="double.IsFinite(raw)"><paramref name="raw"/> is finite.</precondition>
    /// <nothrow/>
    /// <postcondition condition="double.IsFinite(result)">The result is finite.</postcondition>
    public double Apply(double raw)
    {
        if (!double.IsFinite(raw))
            throw new ArgumentOutOfRangeException(nameof(raw));

        // The postcondition is false for large values: with raw and Gain both equal to 1e200, the product overflows to an infinity.
        return (raw * Gain) + Offset;
    }
#else
    /// <summary>
    /// Converts a raw value to a physical value.
    /// </summary>
    /// <param name="raw">The raw value.</param>
    /// <returns>The physical value, which can be an infinity if the product of <paramref name="raw"/> and <see cref="Gain"/> overflows.</returns>
    /// <precondition cref="ArgumentOutOfRangeException" condition="double.IsFinite(raw)"><paramref name="raw"/> is finite.</precondition>
    /// <nothrow/>
    /// <postcondition condition="!double.IsNaN(result)">The result is not NaN.</postcondition>
    public double Apply(double raw)
    {
        if (!double.IsFinite(raw))
            throw new ArgumentOutOfRangeException(nameof(raw));

        return (raw * Gain) + Offset;
    }
#endif
}
