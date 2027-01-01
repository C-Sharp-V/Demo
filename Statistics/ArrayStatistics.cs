namespace CSharpV.Demo.Statistics;

using System;
using System.Linq;
using CSharpV.Contracts;

/// <summary>
/// Statistics on arrays, computed with loops.
/// </summary>
public static class ArrayStatistics
{
    /// <summary>
    /// The largest number of elements of an array in <see cref="Sum"/>.
    /// </summary>
    public const int MaxSumLength = 1_000_000;

    /// <summary>
    /// The largest value in <see cref="FirstMultipleAbove"/>.
    /// </summary>
    public const int MaxValue = 1_000_000;

    /// <summary>
    /// The largest step in <see cref="FirstMultipleAbove"/>.
    /// </summary>
    public const int MaxStep = 1000;

    /// <summary>
    /// The largest number of elements of an array in <see cref="CountSmallerPairs"/>.
    /// </summary>
    public const int MaxPairLength = 1000;

    /// <summary>
    /// The largest number of elements of an array in <see cref="Merge"/>.
    /// </summary>
    public const int MaxMergeLength = 1_000_000;

    /// <summary>
    /// Counts the elements of an array that are greater than a threshold.
    /// </summary>
    /// <param name="values">The array.</param>
    /// <param name="threshold">The threshold.</param>
    /// <returns>The number of elements of <paramref name="values"/> greater than <paramref name="threshold"/>.</returns>
    /// <precondition cref="ArgumentNullException" condition="values is not null"><paramref name="values"/> is not <see langword="null"/>.</precondition>
    /// <nothrow/>
    /// <postcondition condition="0 &lt;= result &amp;&amp; result &lt;= values.Length">The count is at most the number of elements.</postcondition>
    public static int CountAbove(int[] values, int threshold)
    {
        ArgumentNullException.ThrowIfNull(values);

        int count = 0;
        foreach (int value in values)
        {
            Loop.Invariant(0 <= count && count <= values.Position);

            if (value > threshold)
                count = count + 1;
        }

        return count;
    }

#if SHOW_FAILURES
    // This invariant is the condition of the loop: it doesn't hold when the loop exits, when i is end.

    /// <summary>
    /// Counts the elements of a range of an array that are greater than a threshold.
    /// </summary>
    /// <param name="values">The array.</param>
    /// <param name="start">The position of the first element of the range.</param>
    /// <param name="end">The position after the last element of the range.</param>
    /// <param name="threshold">The threshold.</param>
    /// <returns>The number of elements of the range greater than <paramref name="threshold"/>.</returns>
    /// <precondition cref="ArgumentNullException" condition="values is not null"><paramref name="values"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentOutOfRangeException" condition="0 &lt;= start &amp;&amp; start &lt;= end &amp;&amp; end &lt;= values.Length">The range is within the array.</precondition>
    /// <nothrow/>
    /// <postcondition condition="0 &lt;= result &amp;&amp; result &lt;= end - start">The count is at most the number of elements of the range.</postcondition>
    public static int CountAboveInRange(int[] values, int start, int end, int threshold)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (start < 0 || start > end || end > values.Length)
            throw new ArgumentOutOfRangeException(nameof(start));

        int count = 0;
        for (int i = start; i < end; i++)
        {
            Loop.Invariant(start <= i && i < end);
            Loop.Invariant(0 <= count && count <= i - start);

            if (values[i] > threshold)
                count = count + 1;
        }

        return count;
    }
#else
    /// <summary>
    /// Counts the elements of a range of an array that are greater than a threshold.
    /// </summary>
    /// <param name="values">The array.</param>
    /// <param name="start">The position of the first element of the range.</param>
    /// <param name="end">The position after the last element of the range.</param>
    /// <param name="threshold">The threshold.</param>
    /// <returns>The number of elements of the range greater than <paramref name="threshold"/>.</returns>
    /// <precondition cref="ArgumentNullException" condition="values is not null"><paramref name="values"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentOutOfRangeException" condition="0 &lt;= start &amp;&amp; start &lt;= end &amp;&amp; end &lt;= values.Length">The range is within the array.</precondition>
    /// <nothrow/>
    /// <postcondition condition="0 &lt;= result &amp;&amp; result &lt;= end - start">The count is at most the number of elements of the range.</postcondition>
    public static int CountAboveInRange(int[] values, int start, int end, int threshold)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (start < 0 || start > end || end > values.Length)
            throw new ArgumentOutOfRangeException(nameof(start));

        int count = 0;
        for (int i = start; i < end; i++)
        {
            Loop.Invariant(start <= i && i <= end);
            Loop.Invariant(0 <= count && count <= i - start);

            if (values[i] > threshold)
                count = count + 1;
        }

        return count;
    }
#endif

    /// <summary>
    /// Finds the smallest multiple of a step that is greater than a value.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="step">The step.</param>
    /// <returns>The smallest multiple of <paramref name="step"/> greater than <paramref name="value"/>.</returns>
    /// <precondition cref="ArgumentOutOfRangeException" condition="0 &lt;= value &amp;&amp; value &lt;= MaxValue"><paramref name="value"/> is between 0 and <see cref="MaxValue"/>.</precondition>
    /// <precondition cref="ArgumentOutOfRangeException" condition="1 &lt;= step &amp;&amp; step &lt;= MaxStep"><paramref name="step"/> is between 1 and <see cref="MaxStep"/>.</precondition>
    /// <nothrow/>
    /// <postcondition condition="value &lt; result &amp;&amp; result &lt;= value + step">The result is greater than the value, by at most the step.</postcondition>
    public static int FirstMultipleAbove(int value, int step)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(value, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaxValue);
        ArgumentOutOfRangeException.ThrowIfLessThan(step, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(step, MaxStep);

        int multiple = 0;
        do
        {
            multiple = multiple + step;

            Loop.Invariant(0 < multiple && multiple <= value + step);
        }
        while (multiple <= value);

        return multiple;
    }

#if SHOW_FAILURES
    // This loop has no invariant: the verification knows nothing of sum at the start of an iteration, and the addition may overflow.

    /// <summary>
    /// Computes the sum of the bytes of an array.
    /// </summary>
    /// <param name="values">The array.</param>
    /// <returns>The sum of the elements of <paramref name="values"/>.</returns>
    /// <precondition cref="ArgumentNullException" condition="values is not null"><paramref name="values"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentException" condition="values.Length &lt;= MaxSumLength"><paramref name="values"/> has at most <see cref="MaxSumLength"/> elements.</precondition>
    /// <nothrow/>
    /// <postcondition condition="0 &lt;= result &amp;&amp; result &lt;= byte.MaxValue * values.Length">The sum is at most the largest byte times the number of elements.</postcondition>
    public static int Sum(byte[] values)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Length > MaxSumLength)
            throw new ArgumentException("The array has too many elements.", nameof(values));

        int sum = 0;
        foreach (byte value in values)
            sum = sum + value;

        return sum;
    }
#else
    /// <summary>
    /// Computes the sum of the bytes of an array.
    /// </summary>
    /// <param name="values">The array.</param>
    /// <returns>The sum of the elements of <paramref name="values"/>.</returns>
    /// <precondition cref="ArgumentNullException" condition="values is not null"><paramref name="values"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentException" condition="values.Length &lt;= MaxSumLength"><paramref name="values"/> has at most <see cref="MaxSumLength"/> elements.</precondition>
    /// <nothrow/>
    /// <postcondition condition="0 &lt;= result &amp;&amp; result &lt;= byte.MaxValue * values.Length">The sum is at most the largest byte times the number of elements.</postcondition>
    public static int Sum(byte[] values)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Length > MaxSumLength)
            throw new ArgumentException("The array has too many elements.", nameof(values));

        int sum = 0;
        foreach (byte value in values)
        {
            Loop.Invariant(0 <= sum && sum <= byte.MaxValue * values.Position);

            sum = sum + value;
        }

        return sum;
    }
#endif

    /// <summary>
    /// Counts the pairs of an element of an array and an element of another array, where the first element is smaller than the second.
    /// </summary>
    /// <param name="first">The array of the first elements.</param>
    /// <param name="second">The array of the second elements.</param>
    /// <returns>The number of pairs where the element of <paramref name="first"/> is smaller than the element of <paramref name="second"/>.</returns>
    /// <precondition cref="ArgumentNullException" condition="first is not null"><paramref name="first"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentNullException" condition="second is not null"><paramref name="second"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentException" condition="first.Length &lt;= MaxPairLength"><paramref name="first"/> has at most <see cref="MaxPairLength"/> elements.</precondition>
    /// <precondition cref="ArgumentException" condition="second.Length &lt;= MaxPairLength"><paramref name="second"/> has at most <see cref="MaxPairLength"/> elements.</precondition>
    /// <nothrow/>
    /// <postcondition condition="0 &lt;= result &amp;&amp; result &lt;= MaxPairLength * first.Length">The count is at most the number of pairs.</postcondition>
    public static int CountSmallerPairs(int[] first, int[] second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);

        if (first.Length > MaxPairLength)
            throw new ArgumentException("The array has too many elements.", nameof(first));

        if (second.Length > MaxPairLength)
            throw new ArgumentException("The array has too many elements.", nameof(second));

        int count = 0;
        foreach (int x in first)
        {
            Loop.Invariant(0 <= count && count <= MaxPairLength * first.Position);

            foreach (int y in second)
            {
#if SHOW_FAILURES
                // This invariant forgets the pairs already counted with the current element of first: first.Position is the position of this element.
                Loop.Invariant(0 <= count && count <= MaxPairLength * first.Position);
#else
                Loop.Invariant(0 <= count && count <= MaxPairLength * first.Position + second.Position);
#endif

                if (x < y)
                    count = count + 1;
            }
        }

        return count;
    }

    /// <summary>
    /// Finds the largest element of an array.
    /// </summary>
    /// <param name="values">The array.</param>
    /// <returns>The largest element of <paramref name="values"/>.</returns>
    /// <precondition cref="ArgumentNullException" condition="values is not null"><paramref name="values"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentException" condition="values.Length &gt; 0"><paramref name="values"/> is not empty.</precondition>
    /// <nothrow/>
    /// <postcondition condition="values.Contains(result)">The result is an element of the array.</postcondition>
    /// <postcondition condition="values.All(x => x &lt;= result)">No element is greater than the result.</postcondition>
    public static int Max(int[] values)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Length == 0)
            throw new ArgumentException("The array is empty.", nameof(values));

#if SHOW_FAILURES
        // The search starts from 0, which may not be an element of the array: the result is wrong when all elements are negative.
        int max = 0;
#else
        int max = values[0];
#endif
        for (int i = 1; i < values.Length; i++)
        {
            Loop.Invariant(1 <= i && i <= values.Length);
            Loop.Invariant(values.Take(i).Contains(max));
            Loop.Invariant(values.Take(i).All(x => x <= max));

            if (values[i] > max)
                max = values[i];
        }

        return max;
    }

    /// <summary>
    /// Finds the first position of a value in an array.
    /// </summary>
    /// <param name="values">The array.</param>
    /// <param name="value">The value.</param>
    /// <returns>The position of the first element of <paramref name="values"/> equal to <paramref name="value"/>, or -1 if there is none.</returns>
    /// <precondition cref="ArgumentNullException" condition="values is not null"><paramref name="values"/> is not <see langword="null"/>.</precondition>
    /// <nothrow/>
    /// <postcondition condition="-1 &lt;= result &amp;&amp; result &lt; values.Length">The result is -1 or a position in the array.</postcondition>
    /// <postcondition condition="result != -1 || !values.Contains(value)">If the result is -1, the value is not in the array.</postcondition>
    /// <postcondition condition="result == -1 || (values[result] == value &amp;&amp; !values.Take(result).Contains(value))">Otherwise, the value is at this position, and not before.</postcondition>
    public static int IndexOf(int[] values, int value)
    {
        ArgumentNullException.ThrowIfNull(values);

        int i = 0;
        while (i < values.Length)
        {
            Loop.Invariant(0 <= i && i <= values.Length);
            Loop.Invariant(!values.Take(i).Contains(value));

            if (values[i] == value)
                return i;

            i = i + 1;
        }

        return -1;
    }

    /// <summary>
    /// Merges two sorted arrays.
    /// </summary>
    /// <param name="first">The first array, sorted in ascending order.</param>
    /// <param name="second">The second array, sorted in ascending order.</param>
    /// <returns>A new array with the elements of <paramref name="first"/> and <paramref name="second"/>, sorted in ascending order.</returns>
    /// <precondition cref="ArgumentNullException" condition="first is not null"><paramref name="first"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentNullException" condition="second is not null"><paramref name="second"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentException" condition="first.Length &lt;= MaxMergeLength"><paramref name="first"/> has at most <see cref="MaxMergeLength"/> elements.</precondition>
    /// <precondition cref="ArgumentException" condition="second.Length &lt;= MaxMergeLength"><paramref name="second"/> has at most <see cref="MaxMergeLength"/> elements.</precondition>
    /// <nothrow/>
    /// <postcondition condition="result.Length == first.Length + second.Length">The result has as many elements as the two arrays together.</postcondition>
    public static int[] Merge(int[] first, int[] second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);

        if (first.Length > MaxMergeLength)
            throw new ArgumentException("The array has too many elements.", nameof(first));

        if (second.Length > MaxMergeLength)
            throw new ArgumentException("The array has too many elements.", nameof(second));

        int[] merged = new int[first.Length + second.Length];
        int i = 0;
        int j = 0;
        while (i < first.Length || j < second.Length)
        {
            Loop.Invariant(0 <= i && i <= first.Length);
            Loop.Invariant(0 <= j && j <= second.Length);
#if SHOW_FAILURES
            // Nothing states why this loop ends: only one of i and j increases in each iteration, and the verification doesn't guess that their sum always does.
#else
            Loop.Decreases(first.Length - i + second.Length - j);
#endif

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

        return merged;
    }
}
