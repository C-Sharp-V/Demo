# Sensor Demo

This demo shows what the C#V verification brings to code that uses `double`: the values that ordinary tests rarely exercise, NaN and the infinities, and the rounding of every operation.

Each type is small, and shows one aspect:
+ `SensorRange` shows NaN: where a precondition is needed to exclude it, and where the comparisons already handle it.
+ `Calibration` shows overflow: a result that is never NaN, but can be infinite.
+ `Smoother` shows rounding: a postcondition that is true for real numbers, false for doubles, and rejected by the verification.
+ `SensorPipeline` shows how the contracts compose: the postconditions of each step establish the preconditions of the next one. It also shows an invariant on a property that changes.

## Building

| Command | Result |
|---------|--------|
| `dotnet build -c Verification -p:Platform=x64` | The verification succeeds, with no error. |
| `dotnet build -c Verification -p:Platform=x64 -p:DefineConstants=SHOW_FAILURES` | The verification fails, with errors in `SensorRange.Clamp`, `Calibration.Apply`, `Smoother.Update` and `SensorPipeline.Process`, and no other error. |

The `Debug` and `Release` configurations build the code without verifying it.

## NaN

`SensorRange.Contains` has no precondition: it returns `Minimum <= value && value <= Maximum`, and for NaN both comparisons are false, so the result is `false`, which is the expected answer.

`SensorRange.Clamp` is different. It returns `Math.Min(Math.Max(value, Minimum), Maximum)`, and `Math.Max(double.NaN, Minimum)` is NaN: the result would not be within the range, as the postcondition states. The precondition `!double.IsNaN(value)` is what makes the method correct, and the verification forces the method to state it.

The constructor of `Smoother` checks its factor with `!(alpha > 0 && alpha <= 1)`. The apparently equivalent `alpha <= 0 || alpha > 1` would accept NaN.

## Overflow

`Calibration.Apply` returns `(raw * Gain) + Offset`. With finite operands, the product can overflow to an infinity, but it is never NaN, and adding a finite offset to an infinity gives that infinity. The method can promise that its result is not NaN, but not that it is finite: with `raw` and `Gain` both equal to 1e200, the product is infinite. A test with realistic values would not find it.

## Rounding

`Smoother.Update` computes the next value of an exponential moving average with the usual formula, `Value + Alpha * (sample - Value)`. For real numbers, the result is always between `Value` and `sample`. For doubles, it is not:
+ Rounding: with `Value` = 6652060064760840, `sample` = 6514.287936383058 and `Alpha` = 1, the result is 6514, below both.
+ Overflow: with `Value` = `-double.MaxValue` and `sample` = `double.MaxValue`, `sample - Value` overflows, and the result is positive infinity.

This is a known problem of the linear interpolation formula, for which C++ added `std::lerp`. The method clamps the result between the previous value and the sample, which makes the postcondition true, and keeps the value finite, as the constructor requires.

## Composition

`SensorPipeline.Process` calls `Calibration.Apply`, then `SensorRange.Clamp`, then `Smoother.Update`. Its verification never looks at the code of the methods it calls: each call is checked against the contract of the called method.
1. The precondition of `Process`, `double.IsFinite(raw)`, meets the precondition of `Apply`.
2. The postcondition of `Apply`, not NaN, meets the precondition of `Clamp`.
3. The postcondition of `Clamp`, within the range, implies that the clamped value is finite, which meets the precondition of `Update`.
4. The postcondition of `Update`, between the previous value and the sample, which are both within the range, keeps the invariant of the pipeline.

## An Invariant On A Property That Changes

`SensorPipeline` is an object that changes: `Process` replaces its smoother with an updated one. Its invariant, the smoothed value is within the range, reads `Smoother`, a property with a `private` `set` accessor. Only the code of `SensorPipeline` can change it, and the verification checks that each member that does so keeps the invariant. The rest of the program relies on it: at any time, the smoothed value of any pipeline is within the range.

`Smoother` itself is immutable, and `Update` returns a new instance. If it could change, any code with access to the smoother could move its value out of the range, without the pipeline knowing.

`Process` reads `Smoother` into a variable before it calls `Apply` and `Clamp`. The verification knows of a call only what the postconditions state, and those of `Apply` and `Clamp` don't say that the pipeline is unchanged. With the variable, it knows that the updated smoother comes from the one the pipeline had when `Process` was called, which proves the postcondition `Smoother.Alpha == old Smoother.Alpha`.

## Failing Variants

Build with `-p:DefineConstants=SHOW_FAILURES` to compile them instead of the correct versions.

| Member | Variant | Error |
|--------|---------|-------|
| `SensorRange.Clamp` | Without the precondition `!double.IsNaN(value)` and its check. | `CAWD9001: a postcondition could not be proved on this return path`, on `Minimum <= result`. |
| `Calibration.Apply` | With the postcondition `double.IsFinite(result)` instead of `!double.IsNaN(result)`. | `CAWD9001: a postcondition could not be proved on this return path`, on `double.IsFinite(result)`. |
| `Smoother.Update` | `return new(Next, Alpha);`, without the clamping. | `CAWD9001: a postcondition could not be proved on this return path`, on both sides of the first postcondition, and `CAWD9001: a precondition for this call could not be proved`, on the precondition `double.IsFinite(value)` of the constructor. |
| `SensorPipeline.Process` | `Smoother = Previous.Update(Calibrated);`, without the clamping. | `CAWD9001: assertion might not hold`, on the name of the method, which breaks the invariant of the pipeline. |
