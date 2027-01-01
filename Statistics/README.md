# Statistics Demo

This demo shows how loops are verified with C#V. Without help, the verification knows nothing of the variables that a loop assigns, in the body and after the loop: a postcondition that depends on what the loop computed, or the absence of overflow of a counter, cannot be proved, even when it holds. A loop invariant states what remains true at each iteration, and the verification checks it.

The invariants are written in plain C#, with the `C-Sharp-V.LoopInvariant` package. See its [README](https://github.com/C-Sharp-V/LoopInvariant#readme) for the complete rules.

`ArrayStatistics` computes simple statistics on arrays, each with a different kind of loop:
+ `CountAbove` counts the elements greater than a threshold, with a `foreach` loop.
+ `CountAboveInRange` does the same on a range of the array, with a `for` loop.
+ `FirstMultipleAbove` finds the smallest multiple of a step greater than a value, with a `do` loop.
+ `Sum` adds the bytes of an array, and shows that the sum cannot overflow.
+ `CountSmallerPairs` counts pairs of elements of two arrays, with nested `foreach` loops.
+ `Max` finds the largest element of an array, with a `for` loop and invariants on every element already seen.
+ `IndexOf` finds the first position of a value, with a `while` loop, and shows that a value that is not found is not in the array.
+ `Merge` merges two sorted arrays, with a `while` loop that the verification cannot prove to end without help.

## Building

| Command | Result |
|---------|--------|
| `dotnet build -c Verification -p:Platform=x64` | The verification succeeds, with no error. |
| `dotnet build -c Verification -p:Platform=x64 -p:DefineConstants=SHOW_FAILURES` | The verification fails, with errors in `CountAboveInRange`, `Sum`, `CountSmallerPairs`, `Max` and `Merge`, and no other error. |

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

In a `foreach` loop, the invariant often depends on the number of elements already processed, which C# gives no name to. The package writes it `<collection>.Position`:

```csharp
foreach (int value in values)
{
    Loop.Invariant(0 <= count && count <= values.Position);

    if (value > threshold)
        count = count + 1;
}
```

`values.Position` is 0 before the first iteration, and the number of elements after the last one, so the invariant gives the postcondition `count <= values.Length`. The verification already knows that `values.Position` is between 0 and the number of elements: there is no need to state it. `Position` has no value at runtime, and can only be used in an invariant.

## Overflow

`Sum` adds bytes, which are at most 255. The invariant `sum <= byte.MaxValue * values.Position` bounds the sum at each iteration, so that the verification can prove that `sum + value` doesn't overflow. The precondition on the length of the array is required for the same reason: without it, the sum of a very long array would not fit in an `int`.

`FirstMultipleAbove` uses the same idea with a `do` loop, whose invariants are the last statements of the body: they are checked after each iteration, but not before the first one. The invariant `0 < multiple` is false when the loop starts, since `multiple` is 0, and true each time the condition is evaluated.

## Nested Loops

In nested loops, each `foreach` loop has its own position, and the invariant of the inner loop can use the position in the outer loop:

```csharp
foreach (int x in first)
{
    Loop.Invariant(0 <= count && count <= MaxPairLength * first.Position);

    foreach (int y in second)
    {
        Loop.Invariant(0 <= count && count <= MaxPairLength * first.Position + second.Position);

        if (x < y)
            count = count + 1;
    }
}
```

In the body of the outer loop, `first.Position` is the position of the current element `x`, from 0: the current element is not counted until its iteration completes. Each element of `first` adds at most `second.Length` pairs, which is at most `MaxPairLength`.

The bounds use the constant `MaxPairLength` rather than `second.Length`, since the verification proves a product of two variables much less reliably than a product by a constant.

## Invariants On Every Element

The postconditions of `Max` define its result exactly: it is an element of the array, `values.Contains(result)`, and no element is greater, `values.All(x => x <= result)`. The invariants state the same thing of the elements already seen, which are the first `i` elements, `values.Take(i)`:

```csharp
int max = values[0];
for (int i = 1; i < values.Length; i++)
{
    Loop.Invariant(1 <= i && i <= values.Length);
    Loop.Invariant(values.Take(i).Contains(max));
    Loop.Invariant(values.Take(i).All(x => x <= max));

    if (values[i] > max)
        max = values[i];
}
```

After the loop, `i` is `values.Length`, so the first `i` elements are the whole array, and the invariants are the postconditions. This is a common way to find an invariant: take the postcondition, and replace the whole array with the part that the loop has processed.

`IndexOf` does the same with the absence of a value. The invariant `!values.Take(i).Contains(value)` states that the value is not in the elements already seen. When the loop ends without finding the value, it is not in the array.

The queries are only in the contracts and the invariants: at runtime, the methods don't use LINQ.

## Proving That A Loop Ends

The verification also proves that every loop ends. It looks for a value that decreases in each iteration, and usually finds it in the condition of the loop: with `i < values.Length`, it is `values.Length - i`. This is why the other loops of this demo say nothing about it.

The loop of `Merge` takes an element from one array or from the other, so only one of `i` and `j` increases in each iteration. Neither of them proves alone that the loop ends, but the number of elements left in the two arrays does. `Loop.Decreases` states it:

```csharp
while (i < first.Length || j < second.Length)
{
    Loop.Invariant(0 <= i && i <= first.Length);
    Loop.Invariant(0 <= j && j <= second.Length);
    Loop.Decreases(first.Length - i + second.Length - j);

    if (j == second.Length || (i < first.Length && first[i] <= second[j]))
    {
        merged[i + j] = first[i];
        i = i + 1;
    }
    else
    {
        merged[i + j] = second[j];
        j = j + 1;
    }
}
```

The value must be lower at the end of each iteration, and at least 0 at the start, which the two invariants prove here. As with `Loop.Invariant`, the compiler removes the call.

## What The Verification Does Not Show

The postconditions of the counts and of the sum bound the results, but don't define them exactly: they state that the count is at most the number of elements, not that it is the number of elements greater than the threshold. The exact postcondition, `result == values.Count(x => x > threshold)`, is not proved by the current version of C#V, even with the same condition on the elements already seen as an invariant.

In the same way, the postcondition of `Merge` states only the length of the result, not that it is sorted, nor that it has the elements of the two arrays. No precondition requires the arrays to be sorted: if they are not, the result is not sorted either.

## Failing Variants

Build with `-p:DefineConstants=SHOW_FAILURES` to compile them instead of the correct versions.

| Member | Variant | Error |
|--------|---------|-------|
| `CountAboveInRange` | The invariant `start <= i && i < end`, which is the condition of the loop. | `CAWD9001: this loop invariant could not be proved on entry`, for an empty range, and `CAWD9001: this invariant could not be proved to be maintained by the loop`, after the last iteration, both on the invariant. |
| `Sum` | No invariant. | `CAWD9001: result of operation might violate newtype constraint for 'int32'`, on the addition, and `CAWD9001: a postcondition could not be proved on this return path`, on both bounds of the postcondition. |
| `CountSmallerPairs` | The invariant of the inner loop `count <= MaxPairLength * first.Position`, which forgets the pairs already counted with the current element. | `CAWD9001: this invariant could not be proved to be maintained by the loop`, on the invariant of the inner loop. |
| `Max` | The search starts from 0 rather than from the first element. | `CAWD9001: this loop invariant could not be proved on entry`, on the invariant `values.Take(i).Contains(max)`: 0 may not be an element of the array. |
| `Merge` | No `Loop.Decreases`. | `CAWD9001: cannot prove that the loop ends; try adding a call to Loop.Decreases at the start of its body, with a value that decreases at each iteration`, on the loop. |
