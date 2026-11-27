namespace CSharpV.Demo.Sensor;

using System;

/// <summary>
/// The processing of a raw sensor value: calibration, then clamping to the valid range, then smoothing. Each call returns a new instance with the updated smoother.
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
    public Smoother Smoother { get; }

    /// <summary>
    /// Processes a raw value.
    /// </summary>
    /// <param name="raw">The raw value.</param>
    /// <returns>A pipeline with the same calibration and range, and a smoother updated with the processed value.</returns>
    /// <precondition cref="ArgumentOutOfRangeException" condition="double.IsFinite(raw)"><paramref name="raw"/> is finite.</precondition>
    /// <nothrow/>
    /// <postcondition condition="result.Calibration == Calibration &amp;&amp; result.Range == Range">The calibration and the range are unchanged.</postcondition>
    public SensorPipeline Process(double raw)
    {
        if (!double.IsFinite(raw))
            throw new ArgumentOutOfRangeException(nameof(raw));

        double Calibrated = Calibration.Apply(raw);
        double Clamped = Range.Clamp(Calibrated);
        Smoother Updated = Smoother.Update(Clamped);

        return new(Calibration, Range, Updated);
    }
}
