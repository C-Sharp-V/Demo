namespace CSharpV.Demo.Sensor;

using System;

/// <summary>
/// The processing of a raw sensor value: calibration, then clamping to the valid range, then smoothing. Each call updates the smoother.
/// </summary>
/// <invariant condition="Range.Minimum &lt;= Smoother.Value &amp;&amp; Smoother.Value &lt;= Range.Maximum">The smoothed value is within the range.</invariant>
public sealed class SensorPipeline
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SensorPipeline"/> class.
    /// </summary>
    /// <param name="calibration">The calibration of raw values.</param>
    /// <param name="range">The valid range of the calibrated values.</param>
    /// <param name="smoother">The smoother of the values within the range.</param>
    /// <precondition cref="ArgumentNullException" condition="calibration is not null"><paramref name="calibration"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentNullException" condition="range is not null"><paramref name="range"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentNullException" condition="smoother is not null"><paramref name="smoother"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentException" condition="range.Minimum &lt;= smoother.Value &amp;&amp; smoother.Value &lt;= range.Maximum">The value of <paramref name="smoother"/> is within <paramref name="range"/>.</precondition>
    /// <nothrow/>
    /// <postcondition condition="Calibration == calibration &amp;&amp; Range == range &amp;&amp; Smoother == smoother">The pipeline is initialized.</postcondition>
    public SensorPipeline(Calibration calibration, SensorRange range, Smoother smoother)
    {
        ArgumentNullException.ThrowIfNull(calibration);
        ArgumentNullException.ThrowIfNull(range);
        ArgumentNullException.ThrowIfNull(smoother);

        if (!(range.Minimum <= smoother.Value && smoother.Value <= range.Maximum))
            throw new ArgumentException("The value of the smoother is not within the range.", nameof(smoother));

        Calibration = calibration;
        Range = range;
        Smoother = smoother;
    }

    /// <summary>
    /// Gets the calibration of raw values.
    /// </summary>
    /// <nothrow/>
    public Calibration Calibration { get; }

    /// <summary>
    /// Gets the valid range of the calibrated values.
    /// </summary>
    /// <nothrow/>
    public SensorRange Range { get; }

    /// <summary>
    /// Gets the smoother of the values within the range.
    /// </summary>
    /// <nothrow/>
    public Smoother Smoother { get; private set; }

    /// <summary>
    /// Processes a raw value, and updates the smoother with the result.
    /// </summary>
    /// <param name="raw">The raw value.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="double.IsFinite(raw)"><paramref name="raw"/> is finite.</precondition>
    /// <nothrow/>
    /// <postcondition condition="Smoother.Alpha == old Smoother.Alpha">The smoothing factor is unchanged.</postcondition>
    public void Process(double raw)
    {
        if (!double.IsFinite(raw))
            throw new ArgumentOutOfRangeException(nameof(raw));

        // The smoother is read first: during the calls below, it could change, as far as the verification knows.
        Smoother Previous = Smoother;
        double Calibrated = Calibration.Apply(raw);

#if SHOW_FAILURES
        // This forgets the clamping: the calibrated value can be outside the range, and so can the new value of the smoother, which breaks the invariant.
        Smoother = Previous.Update(Calibrated);
#else
        double Clamped = Range.Clamp(Calibrated);

        Smoother = Previous.Update(Clamped);
#endif
    }
}
