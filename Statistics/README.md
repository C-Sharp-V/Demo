# Statistics Demo

This demo shows how loops are verified with C#V. Without help, the verification knows nothing of the variables that a loop assigns, in the body and after the loop: a postcondition that depends on what the loop computed, or the absence of overflow of a counter, cannot be proved, even when it holds. A loop invariant states what remains true at each iteration, and the verification checks it.

The invariants are written in plain C#, with the `C-Sharp-V.LoopInvariant` package. See its [README](https://github.com/C-Sharp-V/LoopInvariant#readme) for the complete rules.

`ArrayStatistics` computes simple statistics on arrays, each with a different kind of loop:
+ `CountAbove` counts the elements greater than a threshold, with a `foreach` loop.
+ `CountAboveInRange` does the same on a range of the array, with a `for` loop.
+ `FirstMultipleAbove` finds the smallest multiple of a step greater than a value, with a `do` loop.
+ `Sum` adds the bytes of an array, and shows that the sum cannot overflow.
+ `CountSmallerPairs` counts pairs of elements of two arrays, with nested `foreach` loops.

## Building

| Command | Result |
|---------|--------|
| `dotnet build -c Verification -p:Platform=x64` | The verification succeeds, with no error. |
| `dotnet build -c Verification -p:Platform=x64 -p:DefineConstants=SHOW_FAILURES` | The verification fails, with errors in `CountAboveInRange`, `Sum` and `CountSmallerPairs`, and no other error. |

The `Debug` and `Release` configurations build the code without verifying it.

## Writing An Invariant

An invariant is a call of `Loop.Invariant`, with a condition, at the start of the body of a `while`, `for` or `foreach` loop:

```csharp
for (int i = start; i < end; i++)
{
    Loop.Invariant(start <= i && i <= end);
    Loop.Invariant(0 <= count && count <= i - start);

    if (values[i] > threshold)
        count = count + 1;
}
```

The calls have no effect at runtime: the compiler removes them, including the evaluation of their condition.

An invariant must hold each time the condition of the loop is evaluated, before the first iteration and after each iteration, including the last one. In the body and after the loop, the verification knows only what the invariants state of the variables that the loop assigns. Here, after the loop, it knows that `i` is `end`, and so that `count` is at most `end - start`, which is the postcondition.

The invariant is not the condition of the loop combined with something else. Although the call is placed where `i < end` is true, the invariant states `i <= end`, which also holds when the loop exits. This is the most common mistake, shown by a failing variant below.

## Counting The Elements Of A Foreach Loop

In a `foreach` loop, the invariant often depends on the number of elements already processed, which C# gives no name to. The package writes it `<collection>.Index`:

```csharp
foreach (int value in values)
{
    Loop.Invariant(0 <= count && count <= values.Index);

    if (value > threshold)
        count = count + 1;
}
```

`values.Index` is 0 before the first iteration, and the number of elements after the last one, so the invariant gives the postcondition `count <= values.Length`. The verification already knows that `values.Index` is between 0 and the number of elements: there is no need to state it. `Index` has no value at runtime, and can only be used in an invariant.

## Overflow

`Sum` adds bytes, which are at most 255. The invariant `sum <= byte.MaxValue * values.Index` bounds the sum at each iteration, so that the verification can prove that `sum + value` doesn't overflow. The precondition on the length of the array is required for the same reason: without it, the sum of a very long array would not fit in an `int`.

`FirstMultipleAbove` uses the same idea with a `do` loop, whose invariants are the last statements of the body: they are checked after each iteration, but not before the first one. The invariant `0 < multiple` is false when the loop starts, since `multiple` is 0, and true each time the condition is evaluated.

## Nested Loops

In nested loops, each `foreach` loop has its own index, and the invariant of the inner loop can use the index of the outer loop:

```csharp
foreach (int x in first)
{
    Loop.Invariant(0 <= count && count <= MaxPairLength * first.Index);

    foreach (int y in second)
    {
        Loop.Invariant(0 <= count && count <= MaxPairLength * first.Index + second.Index);

        if (x < y)
            count = count + 1;
    }
}
```

In the body of the outer loop, `first.Index` is the position of the current element `x`, from 0: the current element is not counted until its iteration completes. Each element of `first` adds at most `second.Length` pairs, which is at most `MaxPairLength`.

The bounds use the constant `MaxPairLength` rather than `second.Length`, since the verification proves a product of two variables much less reliably than a product by a constant.

## What The Verification Does Not Show

The postconditions of the demo bound the results, but don't define them exactly: they state that the count is at most the number of elements, not that it is the number of elements greater than the threshold. A condition that says something of every element of an array, such as "no element is greater than the result" for a maximum, needs a LINQ query such as `All`, whose verification in a loop is not reliable in the current version of C#V.

## Failing Variants

Build with `-p:DefineConstants=SHOW_FAILURES` to compile them instead of the correct versions.

| Member | Variant | Error |
|--------|---------|-------|
| `CountAboveInRange` | The invariant `start <= i && i < end`, which is the condition of the loop. | `CAWD9001: this loop invariant could not be proved on entry`, for an empty range, and `CAWD9001: this invariant could not be proved to be maintained by the loop`, after the last iteration, both on the invariant. |
| `Sum` | No invariant. | `CAWD9001: result of operation might violate newtype constraint for 'int32'`, on the addition, and `CAWD9001: a postcondition could not be proved on this return path`, on both bounds of the postcondition. |
| `CountSmallerPairs` | The invariant of the inner loop `count <= MaxPairLength * first.Index`, which forgets the pairs already counted with the current element. | `CAWD9001: this invariant could not be proved to be maintained by the loop`, on the invariant of the inner loop. |
