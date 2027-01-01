# C#V Demo - Statistics - Specification

This is the specification of the statistics demo, one of the demos of the C#V contract verification in the Demo solution.

Status: specification, 2026-12-23, updated 2027-01-01 with `Merge`. The demo requires Verification 1.2.8 and LoopInvariant 2.1.0 or later, the first versions that support `Loop.Decreases`.

## Purpose

The demo shows the verification of loops with loop invariants, written with the `C-Sharp-V.LoopInvariant` package. Without invariants, the verification knows nothing of the variables that a loop assigns, and a postcondition that depends on what the loop computed cannot be proved.

The demo shows:
+ An invariant in each kind of loop: `foreach`, `for`, `while` and `do`.
+ `Position`, the number of elements that a `foreach` loop has processed, in a single loop and in nested loops.
+ An invariant that proves the absence of overflow.
+ Invariants that state something of every element already seen, with the LINQ queries `All` and `Contains`, and prove postconditions that define the result exactly.
+ The rule that an invariant must also hold when the loop exits, and so is not the condition of the loop.
+ `Loop.Decreases`, which states why a loop ends when the verification cannot find it.

It also uses preconditions, postconditions and the `<nothrow>` tag, as the other demos do.

The reader is a C# developer who discovers C#V and has seen at least one of the other demos. The README explains the invariants and `Loop.Decreases`, and refers to the README of the LoopInvariant package for the complete rules.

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

The namespace is `CSharpV.Demo.Statistics`. The only type is the `public static` class `ArrayStatistics`, in `ArrayStatistics.cs`, which has `using System.Linq;` and `using CSharpV.Contracts;`.

## Conditions With Quantifiers

This section explains the choice of the conditions.

A condition that states something of every element of an array is a LINQ query, such as `values.All(x => x <= max)`, translated as a quantifier. The verifier uses the quantifiers of `Any`, `All` and `Contains` reliably in a loop, including on the elements already seen, such as `values.Take(i)`. `Max` and `IndexOf` use them in their invariants, and their postconditions define the results exactly.

A query that counts elements is not proved in the same way: with the invariant `count == values.Take(values.Position).Count(x => x > threshold)`, the verification of `CountAbove` fails. The postconditions of the counts and of the sum therefore bound the results rather than define them exactly. The README states this limit in its "What The Verification Does Not Show" section.

The bounds of the nested loops use a constant, `MaxPairLength`, rather than the length of the inner array, because a product of two variables is not proved reliably.

## Failing Variants

As in the other demos, some members have a failing variant, compiled only when the `SHOW_FAILURES` symbol is defined, with `#if SHOW_FAILURES` around the variant and `#else` around the correct version. Each variant has a comment, a full sentence, that states the bug and why the verification finds it. Each failing variant replaces a different member, so that all of them are compiled together with `SHOW_FAILURES`.

The failing variants are the classic invariant mistakes: an invariant that is the condition of the loop, a missing invariant, and an invariant of a nested loop that forgets the outer position. The one in `Max` is a mistake in the code, a wrong initial value, that the invariants find. In `Merge`, the call of `Loop.Decreases` is missing.

## Members

The conditions below are written in C#. In the documentation comments, `&&` and `<` are escaped as `&amp;&amp;` and `&lt;`. The contract tags are in the default order: preconditions, then `<nothrow>`, then postconditions. Every method has the `<nothrow>` tag.

| Member | Preconditions | Postconditions |
|--------|---------------|----------------|
| `const int MaxSumLength = 1_000_000` | | |
| `const int MaxValue = 1_000_000` | | |
| `const int MaxStep = 1000` | | |
| `const int MaxPairLength = 1000` | | |
| `const int MaxMergeLength = 1_000_000` | | |
| `static int CountAbove(int[] values, int threshold)` | `values is not null`, `ArgumentNullException`. | `0 <= result && result <= values.Length` |
| `static int CountAboveInRange(int[] values, int start, int end, int threshold)` | `values is not null`, `ArgumentNullException`.<br>`0 <= start && start <= end && end <= values.Length`, `ArgumentOutOfRangeException`. | `0 <= result && result <= end - start` |
| `static int FirstMultipleAbove(int value, int step)` | `0 <= value && value <= MaxValue`, `ArgumentOutOfRangeException`.<br>`1 <= step && step <= MaxStep`, `ArgumentOutOfRangeException`. | `value < result && result <= value + step` |
| `static int Sum(byte[] values)` | `values is not null`, `ArgumentNullException`.<br>`values.Length <= MaxSumLength`, `ArgumentException`. | `0 <= result && result <= byte.MaxValue * values.Length` |
| `static int CountSmallerPairs(int[] first, int[] second)` | `first is not null`, `ArgumentNullException`.<br>`second is not null`, `ArgumentNullException`.<br>`first.Length <= MaxPairLength`, `ArgumentException`.<br>`second.Length <= MaxPairLength`, `ArgumentException`. | `0 <= result && result <= MaxPairLength * first.Length` |
| `static int Max(int[] values)` | `values is not null`, `ArgumentNullException`.<br>`values.Length > 0`, `ArgumentException`. | `values.Contains(result)`<br>`values.All(x => x <= result)` |
| `static int IndexOf(int[] values, int value)` | `values is not null`, `ArgumentNullException`. | `-1 <= result && result < values.Length`<br>`result != -1 \|\| !values.Contains(value)`<br>`result == -1 \|\| (values[result] == value && !values.Take(result).Contains(value))` |
| `static int[] Merge(int[] first, int[] second)` | `first is not null`, `ArgumentNullException`.<br>`second is not null`, `ArgumentNullException`.<br>`first.Length <= MaxMergeLength`, `ArgumentException`.<br>`second.Length <= MaxMergeLength`, `ArgumentException`. | `result.Length == first.Length + second.Length` |

The methods check their arguments with `ArgumentNullException.ThrowIfNull`, the throw helpers of `ArgumentOutOfRangeException`, or an `if` statement and a `throw`.

### CountAbove

A `foreach` loop over `values` that increments `count` for each element greater than `threshold`, with the invariant `0 <= count && count <= values.Position`.

### CountAboveInRange

A `for` loop from `start` to `end` that increments `count` for each element greater than `threshold`, with the invariants `start <= i && i <= end` and `0 <= count && count <= i - start`. The first invariant also proves that the element access `values[i]` is in range.

Failing variant: the first invariant is `start <= i && i < end`, the condition of the loop. The verification reports that it doesn't hold on entry, for an empty range, and that it is not maintained, after the last iteration.

### FirstMultipleAbove

A `do` loop that adds `step` to `multiple`, from 0, while `multiple <= value`, with the invariant `0 < multiple && multiple <= value + step` as the last statement of the body. The invariant doesn't hold before the first iteration, which the README points out. It proves the postcondition, and that the addition doesn't overflow.

The result is a multiple of `step`, as the summary states, but no postcondition states it: the translation doesn't support `%` on a signed integer.

### Sum

A `foreach` loop over `values` that adds each byte to `sum`, with the invariant `0 <= sum && sum <= byte.MaxValue * values.Position`. The invariant proves that the addition doesn't overflow, and gives the postcondition. The precondition on the length is required: `byte.MaxValue * values.Length` must fit in an `int`.

Failing variant: the loop has no invariant. The verification reports that the addition may overflow, and that both bounds of the postcondition may not hold.

### CountSmallerPairs

Two nested `foreach` loops, over `first` and over `second`, that increment `count` for each pair where the element of `first` is smaller than the element of `second`. The outer invariant is `0 <= count && count <= MaxPairLength * first.Position`, and the inner invariant `0 <= count && count <= MaxPairLength * first.Position + second.Position`. In the inner invariant, `first.Position` is the position of the current element of `first`.

Failing variant: the inner invariant is `0 <= count && count <= MaxPairLength * first.Position`, which forgets the pairs already counted with the current element. The verification reports that it is not maintained by the inner loop.

### Max

A `for` loop from 1 that replaces `max`, initially `values[0]`, with each greater element. The invariants are `1 <= i && i <= values.Length`, `values.Take(i).Contains(max)` and `values.Take(i).All(x => x <= max)`. The last two are the postconditions, on the elements already seen.

Failing variant: `max` is initially 0, which gives a wrong result when all elements are negative. The verification reports that the invariant `values.Take(i).Contains(max)` doesn't hold on entry.

### IndexOf

A `while` loop that returns `i` when `values[i]` is `value`, and -1 after the loop, with the invariants `0 <= i && i <= values.Length` and `!values.Take(i).Contains(value)`. The second invariant proves that the value is not in the array when the result is -1, and otherwise that the result is its first position.

### Merge

A `while` loop that copies the smallest of the next elements of `first` and `second` to the result, while `i < first.Length || j < second.Length`, with the invariants `0 <= i && i <= first.Length` and `0 <= j && j <= second.Length`, and `Loop.Decreases(first.Length - i + second.Length - j)`. Only one of `i` and `j` increases in each iteration, so the number of elements left in the two arrays is the value that proves that the loop ends. The preconditions on the lengths are required: the length of the result must fit in an `int`.

The postcondition states only the length of the result. That it is sorted is not stated, and neither is the requirement that the two arrays are sorted, which is only in the documentation of the parameters.

Failing variant: `Loop.Decreases` is missing. The verification reports that it cannot prove that the loop ends.

## Expected Results

| Build | Result |
|-------|--------|
| `Verification` configuration | The verification succeeds, with no error. |
| `Verification` configuration with `SHOW_FAILURES` | The verification fails, with errors in `CountAboveInRange`, `Sum`, `CountSmallerPairs`, `Max` and `Merge`, and no other error. |

The README lists the failing variants and the error each one produces.

## Out Of Scope

+ Postconditions that define a count or a sum exactly, such as the number of elements greater than the threshold (see [Conditions With Quantifiers](#conditions-with-quantifiers)).
+ Postconditions that state that the result of `Merge` is sorted and has the elements of the two arrays.
