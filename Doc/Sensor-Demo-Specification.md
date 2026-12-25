# C#V Demo - Sensor - Specification

This is the specification of the sensor demo, one of the demos of the C#V contract verification in the Demo solution.

Status: specification, 2026-11-24, revised 2026-12-25 to make the pipeline mutable. The demo depends on the support of floating point by the CAWD translation, which is a proposal at this date (see [Prerequisite](#prerequisite)). It is implemented once that support is released.

## Purpose

The demo shows what the verification brings to code that uses `double`: the values that ordinary tests rarely exercise, NaN and the infinities, and the rounding of every operation. Each type of the demo is small, and each one shows one aspect:
+ `SensorRange` shows NaN: where a precondition is needed to exclude it, and where the comparisons already handle it.
+ `Calibration` shows overflow: a result that is never NaN, but can be infinite.
+ `Smoother` shows rounding: a postcondition that is true for real numbers, false for doubles, and rejected by the verification.
+ `SensorPipeline` shows how the contracts compose: the postconditions of each step establish the preconditions of the next one. It also shows an invariant on a property that changes.

Together they use the four kinds of contracts: preconditions, postconditions, type invariants and the `<nothrow>` tag. The `<unverified>` tag is not used and not mentioned.

The reader is a C# developer who discovers C#V. The code must read as ordinary, well-written C#, with contracts that a developer would want to write anyway.

## Prerequisite

The demo needs the support of `double` described in the [floating-point proposal](https://github.com/C-Sharp-V/CawdTranslation/blob/master/Doc/CAWD-FloatingPoint-Proposal.md) of the CAWD translation library, or its final specification. It uses only what the proposal supports:
+ The arithmetic operators `+`, `-` and `*`, and the comparisons.
+ `double.IsNaN` and `double.IsFinite`.
+ `Math.Min` and `Math.Max`.

Before implementing the demo, check the final specification for any difference with the proposal, in particular the rules on NaN in `Math.Min` and `Math.Max`, on which `Clamp` and `Update` depend.

The invariant of `SensorPipeline` reads a property that changes. This needs versions of the C#V analyzer and of the verification package that support invariants over mutable state (C-Sharp-V/CawdTranslation#87).

## Solution Layout

The Demo solution is in the `Demo` folder, next to the other C#V repositories. It contains one project per demo, and this folder for their specifications:

```
Demo/
    Demo.slnx
    Doc/
        Sensor-Demo-Specification.md
    Sensor/
        Sensor.csproj
        SensorRange.cs
        Calibration.cs
        Smoother.cs
        SensorPipeline.cs
        README.md
```

The `Sensor` project is a class library:
+ Target framework `net10.0`, `Nullable` enabled, a fixed `LangVersion`, `Platforms` `x64` and `GenerateDocumentationFile`. As in the other demo projects, no code analysis and no warnings turned into errors.
+ References to `C-Sharp-V.Analyzer` and `C-Sharp-V.Verification`, with `PrivateAssets` set to `all`. The demo references the regular packages only, not their `-Debug` variants, since it shows what a user of C#V writes.
+ Three configurations: `Debug`, `Release`, and `Verification`, which sets `CawdVerify` to `true`, as described in the README of the Verification package.
+ No test project: the verification is what the demo shows.

The namespace is `CSharpV.Demo.Sensor`. The types are `public`, since they show the contracts of a public API, and `sealed`.

## Failing Variants

Some members have a failing variant: a version of the member that looks correct, but that the verification rejects. The failing variants are part of the demo, since they show what the verification finds.

A failing variant is compiled only when the `SHOW_FAILURES` symbol is defined, with `#if SHOW_FAILURES` around the variant and `#else` around the correct version. The reader builds the `Verification` configuration with `-p:DefineConstants=SHOW_FAILURES` to see the errors, without editing the code. Each variant has a comment, a full sentence, that states why it fails.

The README of the project lists the variants and the error each one produces, as the [Expected Results](#expected-results) section does.

## Types

The conditions below are written in C#. In the documentation comments, `&&` and `<` are escaped as `&amp;&amp;` and `&lt;`. The contract tags are in the default order: preconditions, then `<nothrow>`, then postconditions.

Each type has an explicit constructor: its invariant must be established when the instance is created, and the translation doesn't support an `init` accessor with a body. The constructor checks each precondition with a `throw` of the exception given by its `cref`. The properties are get-only auto-properties, except `SensorPipeline.Smoother`, whose `set` accessor is `private`.

### SensorRange

The valid range of the values of a sensor.

Invariant: `double.IsFinite(Minimum) && double.IsFinite(Maximum) && Minimum < Maximum`.

| Member | Preconditions | Postconditions | Nothrow |
|--------|---------------|----------------|---------|
| `SensorRange(double minimum, double maximum)` | `double.IsFinite(minimum)`, `ArgumentOutOfRangeException`.<br>`double.IsFinite(maximum)`, `ArgumentOutOfRangeException`.<br>`minimum < maximum`, `ArgumentException`. | `Minimum == minimum && Maximum == maximum` | Yes |
| `double Minimum { get; }` | | | Yes |
| `double Maximum { get; }` | | | Yes |
| `bool Contains(double value)` | None. | `result == (Minimum <= value && value <= Maximum)` | Yes |
| `double Clamp(double value)` | `!double.IsNaN(value)`, `ArgumentException`. | `Minimum <= result && result <= Maximum`<br>`!(Minimum <= value && value <= Maximum) \|\| result == value` | Yes |

`Contains` returns `Minimum <= value && value <= Maximum`. It needs no precondition: for NaN, both comparisons are false, and so is the result, which is the expected answer. The README points this out.

`Clamp` returns `Math.Min(Math.Max(value, Minimum), Maximum)`.

Failing variant of `Clamp`: the same method without the precondition and its check. `Math.Max(double.NaN, Minimum)` is NaN, so the result is NaN and the first postcondition fails. The fix is the precondition: the verification forces the method to state what it requires.

### Calibration

The conversion of a raw sensor value to a physical value, with a gain and an offset.

Invariant: `double.IsFinite(Gain) && double.IsFinite(Offset)`.

| Member | Preconditions | Postconditions | Nothrow |
|--------|---------------|----------------|---------|
| `Calibration(double gain, double offset)` | `double.IsFinite(gain)`, `ArgumentOutOfRangeException`.<br>`double.IsFinite(offset)`, `ArgumentOutOfRangeException`. | `Gain == gain && Offset == offset` | Yes |
| `double Gain { get; }` | | | Yes |
| `double Offset { get; }` | | | Yes |
| `double Apply(double raw)` | `double.IsFinite(raw)`, `ArgumentOutOfRangeException`. | `!double.IsNaN(result)` | Yes |

`Apply` returns `(raw * Gain) + Offset`. With finite operands, the product can overflow to an infinity, but it is never NaN, and adding a finite offset to an infinity gives that infinity. So the result is never NaN.

Failing variant of `Apply`: the postcondition `double.IsFinite(result)` instead. It fails, since `raw * Gain` overflows for large values, for example with `raw` and `Gain` both equal to 1e200. A test with realistic values would not find it.

### Smoother

An exponential moving average of the values of a sensor. Each update returns a new instance.

Invariant: `double.IsFinite(Value) && Alpha > 0 && Alpha <= 1`.

| Member | Preconditions | Postconditions | Nothrow |
|--------|---------------|----------------|---------|
| `Smoother(double value, double alpha)` | `double.IsFinite(value)`, `ArgumentOutOfRangeException`.<br>`alpha > 0 && alpha <= 1`, `ArgumentOutOfRangeException`. | `Value == value && Alpha == alpha` | Yes |
| `double Value { get; }` | | | Yes |
| `double Alpha { get; }` | | | Yes |
| `Smoother Update(double sample)` | `double.IsFinite(sample)`, `ArgumentOutOfRangeException`. | `Math.Min(Value, sample) <= result.Value && result.Value <= Math.Max(Value, sample)`<br>`result.Alpha == Alpha` | Yes |

`Update` computes the next value with the usual formula, then clamps it between the previous value and the sample:

```cs
double Next = Value + (Alpha * (sample - Value));
double Low = Math.Min(Value, sample);
double High = Math.Max(Value, sample);

return new(Math.Min(Math.Max(Next, Low), High), Alpha);
```

The clamping is needed, which is the point of this type. For real numbers, `Value + Alpha * (sample - Value)` is always between `Value` and `sample`. For doubles, it is not:
+ Rounding: with `Value` = 6652060064760840, `sample` = 6514.287936383058 and `Alpha` = 1, the result is 6514, below both. This counterexample was found by a search over random values with .NET 10 on x64.
+ Overflow: with `Value` = `-double.MaxValue` and `sample` = `double.MaxValue`, `sample - Value` overflows, and the result is positive infinity.

The verification of the clamped version relies on `Next` not being NaN: `Value` and `sample` are finite, so `sample - Value` is finite or infinite, and `Alpha` is neither zero nor infinite, so the product is not NaN, and neither is the sum. The clamped result is then between `Low` and `High`, two finite values, so it is finite, which the constructor requires.

Failing variant of `Update`: `return new(Next, Alpha);`, without the clamping. Both the postcondition and the precondition of the constructor fail. The comment of the variant gives the counterexample above. The README mentions that this is a known problem of the linear interpolation formula, for which C++ added `std::lerp`.

### SensorPipeline

The processing of a raw value: calibration, then clamping to the valid range, then smoothing. Each call updates the smoother.

Invariant: `Range.Minimum <= Smoother.Value && Smoother.Value <= Range.Maximum`. The invariant reads `Smoother`, a property that changes. It is supported because only the code of `SensorPipeline` can write it, and because `Smoother` and `SensorRange` are immutable. The verification checks the invariant in each member that assigns `Smoother`, and assumes it everywhere else. The condition doesn't call `Range.Contains`.

| Member | Preconditions | Postconditions | Nothrow |
|--------|---------------|----------------|---------|
| `SensorPipeline(Calibration calibration, SensorRange range, Smoother smoother)` | `calibration is not null`, `smoother is not null` and `range is not null`, each with `ArgumentNullException`.<br>`range.Minimum <= smoother.Value && smoother.Value <= range.Maximum`, `ArgumentException`. | `Calibration == calibration && Range == range && Smoother == smoother` | Yes |
| `Calibration Calibration { get; }` | | | Yes |
| `SensorRange Range { get; }` | | | Yes |
| `Smoother Smoother { get; private set; }` | | | Yes |
| `void Process(double raw)` | `double.IsFinite(raw)`, `ArgumentOutOfRangeException`. | `Smoother.Alpha == old Smoother.Alpha` | Yes |

`Process` calls `Calibration.Apply(raw)`, then `Range.Clamp` on its result, then `Smoother.Update` on the clamped value, and assigns the result to `Smoother`. It reads `Smoother` into a local variable before the first call: the verification assumes that `Apply` and `Clamp` can change it, and could not prove the postcondition otherwise. A comment explains this.

Failing variant of `Process`: `Smoother = Previous.Update(Calibrated);`, without the clamping. The verification reports that the invariant may not hold. It doesn't report the precondition of `Update`, since the failing variant of `Apply`, compiled in the same build, promises a finite result.

`Process` shows the composition of the contracts, which the README explains step by step:
+ The precondition of `Process` meets the precondition of `Apply`.
+ The postcondition of `Apply`, not NaN, meets the precondition of `Clamp`.
+ The postcondition of `Clamp`, within the range, implies that the clamped value is finite, which meets the precondition of `Update`.
+ The postcondition of `Update`, between the previous value and the sample, which are both within the range, keeps the invariant of the pipeline.

None of these steps looks at the code of the called methods: each call is verified against the contract of the method it calls.

## Expected Results

| Build | Result |
|-------|--------|
| `Verification` configuration | The verification succeeds, with no error. |
| `Verification` configuration with `SHOW_FAILURES` | The verification fails, with errors in `SensorRange.Clamp`, `Calibration.Apply`, `Smoother.Update` and `SensorPipeline.Process`, and no other error. |

The README lists the error of each failing variant, as reported by the build, once the implementation gives their exact text.

## Out Of Scope

+ `Math.Sqrt`, `Math.Pow` and the other functions that the floating-point support excludes. A demo of a statistic, such as a standard deviation, waits for their support.
+ `float`: the demo uses `double` only. Everything it shows applies to `float` the same way.
+ Division: it would only add the rule that a division by zero is an error, which the integer demos can show.
