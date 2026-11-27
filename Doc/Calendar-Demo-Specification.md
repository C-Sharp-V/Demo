# C#V Demo - Calendar - Specification

This is the specification of the calendar demo, one of the demos of the C#V contract verification in the Demo solution.

Status: specification, 2026-11-24. The demo uses only integers, and the features of the current version of the CAWD translation.

## Purpose

The demo shows the verification of code that everyone thinks they know: the rules of the Gregorian calendar. Dates are a classic source of bugs at the boundaries, February 29, the last day of a month, December 31, and the last supported year, which tests often miss. The verification checks every date, not the dates someone thought of.

The demo uses the four kinds of contracts:
+ Preconditions on the arguments of every public member, with the exceptions that the code throws.
+ Postconditions that state exactly what the methods compute, including the cases at the end of a month and of a year.
+ Type invariants: a `Date` is always a valid date, and a `DateRange` never ends before it starts.
+ The `<nothrow>` tag on every member: the only exceptions are those of the preconditions.

It also shows that the verification proves the absence of overflow: the year after 9999 cannot be created, and the precondition that prevents it is required by the verification, not by a test.

The `<unverified>` tag is not used and not mentioned.

The reader is a C# developer who discovers C#V. The code must read as ordinary, well-written C#, with contracts that a developer would want to write anyway.

## Solution Layout

The Demo solution is in the `Demo` folder, next to the other C#V repositories, with one project per demo, as described in the [sensor demo specification](Sensor-Demo-Specification.md#solution-layout). This demo adds:

```
Demo/
    Doc/
        Calendar-Demo-Specification.md
    Calendar/
        Calendar.csproj
        Date.cs
        Date.Rules.cs
        DateRange.cs
        README.md
```

The `Calendar` project has the same settings, package references and configurations as the `Sensor` project: a class library for `net10.0`, with the `Debug`, `Release` and `Verification` configurations, and no test project.

The namespace is `CSharpV.Demo.Calendar`. The types are `public` and `sealed`.

`Date` is split into two partial files: `Date.cs` for the instance members, and `Date.Rules.cs` for the static members that state the rules of the calendar.

## Conditions And Pure Methods

This section explains a constraint of the design.

A condition, in a precondition, a postcondition or an invariant, can call a method of the compilation only if it is a pure method: a method whose body is a single expression, as specified in the Pure Methods section of the CAWD translation library specification. A method that checks its arguments has several statements, and cannot be called in a condition.

The demo therefore separates two kinds of members:
+ Public pure members, which are total: they have no precondition, accept any argument, and can be called in conditions. These are `IsValid`, `IsLastDayOfMonth`, `IsBefore` and `IsSameDay`.
+ Public members that check their arguments, and state their result with postconditions written with the pure members. These are `IsLeapYear`, `DaysInMonth`, the constructors, `NextDay`, `PreviousDay`, and the members of `DateRange`.

The pure members call private pure members, `MonthLength` and `IsLeap`, which are total too. A condition of a public member names only public members, but the members it calls can call private ones.

The README explains this pattern briefly, since the reader will meet it in any code verified with C#V.

## Failing Variants

As in the sensor demo, some members have a failing variant, compiled only when the `SHOW_FAILURES` symbol is defined, with `#if SHOW_FAILURES` around the variant and `#else` around the correct version. The reader builds the `Verification` configuration with `-p:DefineConstants=SHOW_FAILURES` to see the errors. Each variant has a comment, a full sentence, that states the bug and why the verification finds it.

The failing variants are the classic date bugs: a forgotten December, a month assumed to have 31 days, and a missing bound on the year.

Each failing variant replaces a different member, so that all of them are compiled together with `SHOW_FAILURES`, and each error appears once.

## Types

The conditions below are written in C#. In the documentation comments, `&&` and `<` are escaped as `&amp;&amp;` and `&lt;`. The contract tags are in the default order: preconditions, then `<nothrow>`, then postconditions. Every member has the `<nothrow>` tag.

### Date

A date of the Gregorian calendar, from January 1 of year 1 to December 31 of year 9999, the range of `DateOnly`.

Invariant: `IsValid(Year, Month, Day)`.

`Date` is a class with reference equality. It has no `Equals` override: dates are compared with `IsSameDay` and `IsBefore`.

#### Rules Of The Calendar (`Date.Rules.cs`)

| Member | Preconditions | Postconditions |
|--------|---------------|----------------|
| `const int MinYear = 1` | | |
| `const int MaxYear = 9999` | | |
| `static bool IsValid(int year, int month, int day)` | None. Pure. | |
| `static bool IsLeapYear(int year)` | `year >= MinYear && year <= MaxYear`, `ArgumentOutOfRangeException`. | `result == IsValid(year, 2, 29)` |
| `static int DaysInMonth(int year, int month)` | `year >= MinYear && year <= MaxYear`, `ArgumentOutOfRangeException`.<br>`month >= 1 && month <= 12`, `ArgumentOutOfRangeException`. | `result >= 28 && result <= 31`<br>`IsValid(year, month, result)`<br>`!IsValid(year, month, result + 1)` |
| `private static int MonthLength(int year, int month)` | None. Pure. | |
| `private static bool IsLeap(int year)` | None. Pure. | |

`IsValid` returns `year >= MinYear && year <= MaxYear && month >= 1 && month <= 12 && day >= 1 && day <= MonthLength(year, month)`.

`MonthLength` returns 29 or 28 for February, depending on `IsLeap(year)`, 30 for April, June, September and November, and 31 otherwise, with conditional operators, since a pure method cannot contain a `switch` expression. It is also called for a month out of range, where its result doesn't matter.

`IsLeap` returns `year > 0 && (uint)year % 4 == 0 && ((uint)year % 100 != 0 || (uint)year % 400 == 0)`. The remainder is computed on the unsigned value: the translation doesn't support `%` on a signed integer, since C# and Dafny disagree on the sign of the remainder of a negative value. The test `year > 0`, evaluated first, guarantees that the conversion to `uint` doesn't overflow, which the verification checks. The comment of `IsLeap` states this.

`IsLeapYear` and `DaysInMonth` check their arguments with `ArgumentOutOfRangeException.ThrowIfLessThan` and `ThrowIfGreaterThan`, then return `IsLeap(year)` and `MonthLength(year, month)`.

The postconditions of `IsLeapYear` and `DaysInMonth` don't repeat the implementation: they state what the result means. A leap year is a year in which February 29 exists, and the number of days of a month is its last valid day.

#### Instance Members (`Date.cs`)

| Member | Preconditions | Postconditions |
|--------|---------------|----------------|
| `static readonly Date MinValue` | | January 1 of `MinYear`. |
| `static readonly Date MaxValue` | | December 31 of `MaxYear`. |
| `Date(int year, int month, int day)` | `year >= MinYear && year <= MaxYear`, `ArgumentOutOfRangeException`.<br>`month >= 1 && month <= 12`, `ArgumentOutOfRangeException`.<br>`IsValid(year, month, day)`, `ArgumentOutOfRangeException`. | `Year == year && Month == month && Day == day` |
| `int Year { get; }`, `int Month { get; }`, `int Day { get; }` | | |
| `bool IsLastDayOfMonth { get; }` | None. Pure getter. | |
| `bool IsBefore(Date other)` | None. Pure. | |
| `bool IsSameDay(Date other)` | None. Pure. | |
| `static Date NextDay(Date date)` | `date is not null`, `ArgumentNullException`.<br>`date.IsBefore(MaxValue)`, `ArgumentOutOfRangeException`. | See below. |
| `static Date PreviousDay(Date date)` | `date is not null`, `ArgumentNullException`.<br>`MinValue.IsBefore(date)`, `ArgumentOutOfRangeException`. | See below. |

The constructor checks the year and the month with the throw helpers, and the day with `if (!IsValid(year, month, day))` and a `throw` of `ArgumentOutOfRangeException`. The third precondition is the whole validity of the date: its condition cannot call `DaysInMonth`, which is not a pure method.

`IsLastDayOfMonth` returns `Day == MonthLength(Year, Month)`.

`IsBefore` returns `Year < other.Year || (Year == other.Year && (Month < other.Month || (Month == other.Month && Day < other.Day)))`. `IsSameDay` returns `Year == other.Year && Month == other.Month && Day == other.Day`. Since they are pure, they have no precondition and don't check that `other` is not null: the verification reports a call with an argument that can be `null`. Their documentation states that `other` must not be `null`, and their parameter is not nullable.

`NextDay` and `PreviousDay` are static, since their precondition is on the date itself: the exception of a precondition derives from `ArgumentException`, and an instance method has no argument for it.

Postconditions of `NextDay`:
+ `date.IsLastDayOfMonth || (result.Year == date.Year && result.Month == date.Month && result.Day == date.Day + 1)`: within a month, the next day.
+ `!date.IsLastDayOfMonth || date.Month == 12 || (result.Year == date.Year && result.Month == date.Month + 1 && result.Day == 1)`: at the end of a month, the first day of the next month.
+ `!date.IsLastDayOfMonth || date.Month != 12 || (result.Year == date.Year + 1 && result.Month == 1 && result.Day == 1)`: at the end of a year, January 1 of the next year.
+ `date.IsBefore(result)`.

Postconditions of `PreviousDay`:
+ `date.Day == 1 || (result.Year == date.Year && result.Month == date.Month && result.Day == date.Day - 1)`.
+ `date.Day != 1 || date.Month == 1 || (result.Year == date.Year && result.Month == date.Month - 1 && result.IsLastDayOfMonth)`.
+ `date.Day != 1 || date.Month != 1 || (result.Year == date.Year - 1 && result.Month == 12 && result.Day == 31)`.
+ `result.IsBefore(date)`.

C# has no implication operator, so each case is written as `!condition || consequence`. The README shows how to read them.

The implementation of `NextDay` creates the result with the constructor: `new(date.Year, date.Month, date.Day + 1)` within a month, `new(date.Year, date.Month + 1, 1)` at the end of a month, and `new(date.Year + 1, 1, 1)` at the end of a year. `PreviousDay` uses `DaysInMonth` to find the last day of the previous month. Each creation must meet the preconditions of the constructor, which the verification checks.

Failing variants:
+ `NextDay` that forgets December: at the end of a month, it always returns `new(date.Year, date.Month + 1, 1)`. The verification reports that the precondition of the constructor on the month may not hold, for December 31.
+ `PreviousDay` that assumes 31 days: on the first day of a month, it returns `new(date.Year, date.Month - 1, 31)`. The verification reports that the precondition `IsValid` of the constructor may not hold, for example on May 1, since April has 30 days.

The missing bound on the year is shown by `DateRange.ExtendToNextDay` (see [DateRange](#daterange)): without its precondition, the error is reported at its call of `NextDay`, which shows that the precondition of `NextDay` is an obligation of its callers.

### DateRange

A range of dates, both included.

Invariant: `!End.IsBefore(Start)`.

The invariant reads the get-only properties of `Start` and `End`, two immutable instances, through the pure method `IsBefore`.

| Member | Preconditions | Postconditions |
|--------|---------------|----------------|
| `DateRange(Date start, Date end)` | `start is not null`, `ArgumentNullException`.<br>`end is not null`, `ArgumentNullException`.<br>`!end.IsBefore(start)`, `ArgumentException`. | `Start == start && End == end` |
| `Date Start { get; }`, `Date End { get; }` | | |
| `bool Contains(Date date)` | `date is not null`, `ArgumentNullException`. | `result == (!date.IsBefore(Start) && !End.IsBefore(date))` |
| `bool Overlaps(DateRange other)` | `other is not null`, `ArgumentNullException`. | `result == (!other.End.IsBefore(Start) && !End.IsBefore(other.Start))` |
| `static DateRange ExtendToNextDay(DateRange range)` | `range is not null`, `ArgumentNullException`.<br>`range.End.IsBefore(Date.MaxValue)`, `ArgumentOutOfRangeException`. | `result.Start == range.Start && range.End.IsBefore(result.End)` |

`Contains` and `Overlaps` check their argument with `ArgumentNullException.ThrowIfNull`, then return the expression of their postcondition.

`ExtendToNextDay` returns `new(range.Start, Date.NextDay(range.End))`. It is static for the same reason as `NextDay`: its precondition is on the range itself. Its postcondition cannot state that the new end is the day after the old one with `Date.NextDay`, which is not pure, so it states that the new end is after the old one. The verification of the creation relies on the postcondition `date.IsBefore(result)` of `NextDay`, and on the invariant of `range`: the start is not after the old end, which is before the new end, so the invariant of the new range holds.

Failing variant: `ExtendToNextDay` without the precondition `range.End.IsBefore(Date.MaxValue)` and its check. The verification reports that the precondition of `NextDay` may not hold at the call, when the range ends on December 31 of year 9999.

## Expected Results

| Build | Result |
|-------|--------|
| `Verification` configuration | The verification succeeds, with no error. |
| `Verification` configuration with `SHOW_FAILURES` | The verification fails, with errors in `NextDay`, `PreviousDay` and `ExtendToNextDay`, and no other error. |

The README lists the failing variants and the error each one produces, once the implementation gives their exact text.

## What The Demo Does Not Show

The README states one limit clearly, since a reader might expect otherwise: the verification checks that the code agrees with its contracts, not that the contracts are right. The rule of leap years in `IsLeap` is the definition that everything else relies on. If it were wrong, for example without the exception for years divisible by 100, every member would still verify, since each postcondition is written with `IsValid`, and so with that rule. Contracts move the question from "is the code right" to "is the specification right", which is smaller and easier to review, but it remains.

## Out Of Scope

+ Adding or subtracting a number of days, and the number of days between two dates. Without loop invariants, a loop over the days cannot be verified, and a direct formula needs divisions whose verification is costly. A later version of the demo can add them when loop invariants are supported.
+ The day of the week, for the same reason.
+ Equality members (`Equals`, `GetHashCode`, `==`), comparison interfaces and formatting.
