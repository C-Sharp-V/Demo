# C#V Demo - Statistics - Specification

This is the specification of the statistics demo, one of the demos of the C#V contract verification in the Demo solution.

Status: specification, 2026-12-21. The demo uses Verification 1.2.3 and LoopInvariant 1.0.0, the first versions that support loop invariants.

## Purpose

The demo shows the verification of loops with loop invariants, written with the `C-Sharp-V.LoopInvariant` package. Without invariants, the verification knows nothing of the variables that a loop assigns, and a postcondition that depends on what the loop computed cannot be proved.

The demo shows:
+ An invariant in each kind of loop: `foreach`, `for` and `do`.
+ `Index`, the number of elements that a `foreach` loop has processed, in a single loop and in nested loops.
+ An invariant that proves the absence of overflow.
+ The rule that an invariant must also hold when the loop exits, and so is not the condition of the loop.

It also uses preconditions, postconditions and the `<nothrow>` tag, as the other demos do.

The reader is a C# developer who discovers C#V and has seen at least one of the other demos. The README explains the invariants, and refers to the README of the LoopInvariant package for the complete rules.

## Solution Layout

The Demo solution is in the `Demo` folder, next to the other C#V repositories, with one project per demo, as described in the [sensor demo specification](Sensor-Demo-Specification.md#solution-layout). This demo adds:

```
Demo/
    Doc/
        Statistics-Demo-Specification.md
    Statistics/
        Statistics.csproj
        ArrayStatistics.cs
        README.md
```

The `Statistics` project has the same settings and configurations as the `Calendar` project, and one more package reference, `C-Sharp-V.LoopInvariant`, with `PrivateAssets` set to `all`.

The namespace is `CSharpV.Demo.Statistics`. The only type is the `public static` class `ArrayStatistics`, in `ArrayStatistics.cs`, which has `using CSharpV.Contracts;`.

## Conditions Without Quantifiers

This section explains a constraint of the design.

A condition that states something of every element of an array needs a LINQ query, such as `values.All(x => x <= max)`. The current version of the translation gives each lambda of a query as a Dafny lambda applied to the elements, in a quantifier without a trigger, and the verifier then uses such a quantifier in a loop only by chance: the same invariant can be proved in one build and not in the next. The demo therefore uses only invariants without quantifiers, which are proved reliably, and its postconditions bound the results rather than define them exactly.

For the same reason, the bounds of the nested loops use a constant, `MaxPairLength`, rather than the length of the inner array: a product of two variables is not proved reliably either.

The README states this limit in its "What The Verification Does Not Show" section.

## Failing Variants

As in the other demos, some members have a failing variant, compiled only when the `SHOW_FAILURES` symbol is defined, with `#if SHOW_FAILURES` around the variant and `#else` around the correct version. Each variant has a comment, a full sentence, that states the bug and why the verification finds it. Each failing variant replaces a different member, so that all of them are compiled together with `SHOW_FAILURES`.

The failing variants are the classic invariant mistakes: an invariant that is the condition of the loop, a missing invariant, and an invariant of a nested loop that forgets the outer index.

## Members

The conditions below are written in C#. In the documentation comments, `&&` and `<` are escaped as `&amp;&amp;` and `&lt;`. The contract tags are in the default order: preconditions, then `<nothrow>`, then postconditions. Every method has the `<nothrow>` tag.

| Member | Preconditions | Postconditions |
|--------|---------------|----------------|
| `const int MaxSumLength = 1_000_000` | | |
| `const int MaxValue = 1_000_000` | | |
| `const int MaxStep = 1000` | | |
| `const int MaxPairLength = 1000` | | |
| `static int CountAbove(int[] values, int threshold)` | `values is not null`, `ArgumentNullException`. | `0 <= result && result <= values.Length` |
| `static int CountAboveInRange(int[] values, int start, int end, int threshold)` | `values is not null`, `ArgumentNullException`.<br>`0 <= start && start <= end && end <= values.Length`, `ArgumentOutOfRangeException`. | `0 <= result && result <= end - start` |
| `static int FirstMultipleAbove(int value, int step)` | `0 <= value && value <= MaxValue`, `ArgumentOutOfRangeException`.<br>`1 <= step && step <= MaxStep`, `ArgumentOutOfRangeException`. | `value < result && result <= value + step` |
| `static int Sum(byte[] values)` | `values is not null`, `ArgumentNullException`.<br>`values.Length <= MaxSumLength`, `ArgumentException`. | `0 <= result && result <= byte.MaxValue * values.Length` |
| `static int CountSmallerPairs(int[] first, int[] second)` | `first is not null`, `ArgumentNullException`.<br>`second is not null`, `ArgumentNullException`.<br>`first.Length <= MaxPairLength`, `ArgumentException`.<br>`second.Length <= MaxPairLength`, `ArgumentException`. | `0 <= result && result <= MaxPairLength * first.Length` |

The methods check their arguments with `ArgumentNullException.ThrowIfNull`, the throw helpers of `ArgumentOutOfRangeException`, or an `if` statement and a `throw`.

### CountAbove

A `foreach` loop over `values` that increments `count` for each element greater than `threshold`, with the invariant `0 <= count && count <= values.Index`.

### CountAboveInRange

A `for` loop from `start` to `end` that increments `count` for each element greater than `threshold`, with the invariants `start <= i && i <= end` and `0 <= count && count <= i - start`. The first invariant also proves that the element access `values[i]` is in range.

Failing variant: the first invariant is `start <= i && i < end`, the condition of the loop. The verification reports that it doesn't hold on entry, for an empty range, and that it is not maintained, after the last iteration.

### FirstMultipleAbove

A `do` loop that adds `step` to `multiple`, from 0, while `multiple <= value`, with the invariant `0 < multiple && multiple <= value + step` as the last statement of the body. The invariant doesn't hold before the first iteration, which the README points out. It proves the postcondition, and that the addition doesn't overflow.

The result is a multiple of `step`, as the summary states, but no postcondition states it: the translation doesn't support `%` on a signed integer.

### Sum

A `foreach` loop over `values` that adds each byte to `sum`, with the invariant `0 <= sum && sum <= byte.MaxValue * values.Index`. The invariant proves that the addition doesn't overflow, and gives the postcondition. The precondition on the length is required: `byte.MaxValue * values.Length` must fit in an `int`.

Failing variant: the loop has no invariant. The verification reports that the addition may overflow, and that both bounds of the postcondition may not hold.

### CountSmallerPairs

Two nested `foreach` loops, over `first` and over `second`, that increment `count` for each pair where the element of `first` is smaller than the element of `second`. The outer invariant is `0 <= count && count <= MaxPairLength * first.Index`, and the inner invariant `0 <= count && count <= MaxPairLength * first.Index + second.Index`. In the inner invariant, `first.Index` is the position of the current element of `first`.

Failing variant: the inner invariant is `0 <= count && count <= MaxPairLength * first.Index`, which forgets the pairs already counted with the current element. The verification reports that it is not maintained by the inner loop.

## Expected Results

| Build | Result |
|-------|--------|
| `Verification` configuration | The verification succeeds, with no error. |
| `Verification` configuration with `SHOW_FAILURES` | The verification fails, with errors in `CountAboveInRange`, `Sum` and `CountSmallerPairs`, and no other error. |

The README lists the failing variants and the error each one produces.

## Out Of Scope

+ Postconditions that define the results exactly, such as the number of elements greater than the threshold, the maximum of an array, or the absence of a value, which need quantifiers (see [Conditions Without Quantifiers](#conditions-without-quantifiers)).
+ A `while` loop: the verifier infers the bounds of a simple counter by itself, so that the invariant of a search such as `IndexOf` is not needed, and the example would not show why invariants matter.
+ LINQ in the same file as `Index`: with `using System.Linq;` in the same scope as `using CSharpV.Contracts;`, the method `Enumerable.Index` and the property `Index` of the package are ambiguous (CS9339).
