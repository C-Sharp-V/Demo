# Calendar Demo

This demo shows what the C#V verification brings to code that everyone thinks they know: the rules of the Gregorian calendar. Dates are a classic source of bugs at the boundaries, February 29, the last day of a month, December 31, and the last supported year, which tests often miss. The verification checks every date, not the dates someone thought of.

+ `Date` is a date from January 1 of year 1 to December 31 of year 9999, the range of `DateOnly`. Its invariant states that it is always a valid date.
+ `DateRange` is a range of dates, both included. Its invariant states that it never ends before it starts.

The demo uses the four kinds of contracts: preconditions, postconditions, type invariants, and the `<nothrow>` tag, which states that the only exceptions are those of the preconditions.

## Building

| Command | Result |
|---------|--------|
| `dotnet build -c Verification -p:Platform=x64` | The verification succeeds, with no error. |
| `dotnet build -c Verification -p:Platform=x64 -p:DefineConstants=SHOW_FAILURES` | The verification fails, with errors in `Date.NextDay`, `Date.PreviousDay` and `DateRange.ExtendToNextDay`, and no other error. |

The `Debug` and `Release` configurations build the code without verifying it.

## Pure Methods In Conditions

A condition can call a method only if it is a pure method: a method whose body is a single expression. A method that checks its arguments has several statements, and cannot be called in a condition.

The demo therefore separates two kinds of members:
+ Pure members, which accept any argument and can be called in conditions: `IsValid`, `IsLastDayOfMonth`, `IsBefore` and `IsSameDay`.
+ Members that check their arguments, and state their result with postconditions written with the pure members: `IsLeapYear`, `DaysInMonth`, the constructors, `NextDay`, `PreviousDay`, and the members of `DateRange`.

You will meet this pattern in any code verified with C#V.

## Reading The Postconditions

The postconditions of `IsLeapYear` and `DaysInMonth` don't repeat the implementation: they state what the result means. A leap year is a year in which February 29 exists, and the number of days of a month is its last valid day.

C# has no implication operator, so each case of `NextDay` and `PreviousDay` is written as `!condition || consequence`. For example, this postcondition of `NextDay` reads "if the date is the last day of a month other than December, the result is the first day of the next month":

```csharp
!date.IsLastDayOfMonth || date.Month == 12 || (result.Year == date.Year && result.Month == date.Month + 1 && result.Day == 1)
```

## Overflow

`NextDay` has the precondition `date.IsBefore(MaxValue)`: the day after December 31 of year 9999 cannot be created. This precondition is required by the verification, not by a test: without it, the call of the constructor with the year 10000 would not meet its precondition.

The precondition is also an obligation of the callers. `DateRange.ExtendToNextDay` calls `NextDay` on the end of the range, so it must have the same bound on the end, as the failing variant below shows.

`IsLeap` computes the remainders on the unsigned value of the year, since C# and Dafny disagree on the sign of the remainder of a negative value. The test `year > 0`, evaluated first, guarantees that the conversion to `uint` doesn't overflow, which the verification checks.

## What The Verification Does Not Show

The verification checks that the code agrees with its contracts, not that the contracts are right. The rule of leap years in `IsLeap` is the definition that everything else relies on. If it were wrong, for example without the exception for years divisible by 100, every member would still verify, since each postcondition is written with `IsValid`, and so with that rule.

Contracts move the question from "is the code right" to "is the specification right", which is smaller and easier to review, but it remains.

## Failing Variants

Build with `-p:DefineConstants=SHOW_FAILURES` to compile them instead of the correct versions.

| Member | Variant | Error |
|--------|---------|-------|
| `Date.NextDay` | At the end of a month, always `return new(date.Year, date.Month + 1, 1);`, which forgets December. | `CAWD9001: a precondition for this call could not be proved`, on the precondition `month >= 1 && month <= 12` of the constructor. |
| `Date.PreviousDay` | On the first day of a month, `return new(date.Year, date.Month - 1, 31);`, which assumes that every month has 31 days. | `CAWD9001: a precondition for this call could not be proved`, on the precondition `IsValid(year, month, day)` of the constructor. |
| `DateRange.ExtendToNextDay` | Without the precondition `range.End.IsBefore(Date.MaxValue)` and its check. | `CAWD9001: a precondition for this call could not be proved`, on the precondition `date.IsBefore(MaxValue)` of `Date.NextDay`. |
