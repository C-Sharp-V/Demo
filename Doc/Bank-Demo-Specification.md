# C#V Demo - Bank Account - Specification

This is the specification of the bank account demo, one of the demos of the C#V contract verification in the Demo solution.

Status: specification, 2026-11-24, revised 2026-11-26 for MpfrDotNet 1.1.1, and 2026-12-24 to make the account mutable. The demo depends on the support of exact rationals by the CAWD translation, which is a proposal at this date, with backlog items C-Sharp-V/CawdTranslation#60, #61 and #62 (see [Prerequisite](#prerequisite)). It is implemented once that support is released.

## Purpose

Money is the classic case where `double` gives wrong answers and fixed-point integers make the code awkward. The demo uses exact rational numbers, the `mpq_t` type of MpfrDotNet, and shows that the verification then reasons on the exact amounts the code computes:
+ Deposits, withdrawals and transfers have exact postconditions, such as a transfer that leaves the total unchanged.
+ Interest is computed exactly, then rounded to whole cents explicitly, with a postcondition that bounds the rounding error.
+ The invariants of an account are that its balance is never negative and always a whole number of cents. The rounding of interest is what keeps the second one, and the verification checks it.

The demo uses the four kinds of contracts: preconditions, postconditions, type invariants and the `<nothrow>` tag, and three `Debug.Assert` statements that give the verification an intermediate step (see [Account](#account)). The `<unverified>` tag is not used and not mentioned.

The reader is a C# developer who discovers C#V. The code must read as ordinary, well-written C#, with contracts that a developer would want to write anyway.

## Prerequisite

The demo needs the support of `mpq_t` and `mpz_t` described in the [exact rationals proposal](https://github.com/C-Sharp-V/CawdTranslation/blob/master/Doc/Proposal/CAWD-Rational-Proposal.md) of the CAWD translation library, or its final specification, and the `dlebansais.MpfrDotNet` package, version 1.1.1 or later. Version 1.1.1 has what the demo needs: every value is canonical, and the finalizers release the native memory of the temporaries the demo computes with.

It uses only what the proposal supports: the operators of `mpq_t`, including the comparison with a `long`, `Sign`, `GetNumerator()`, `GetDenominator()`, `Quotient` of `mpz_t` with `Rounding.TowardNegativeInfinity`, the constructors from a `long`, from a numerator and a denominator, and from an `mpz_t`.

MpfrDotNet has no `Floor()` method on `mpq_t`, by design: like GMP, it gives access to the numerator and the denominator, and leaves rounding to the integer division. The demo computes the floor itself, with `Money.Floor` (see [Money](#money)).

The overloads of the constructors with a `canonicalize` parameter are obsolete in MpfrDotNet 1.1.1, and the build treats their use as an error: the demo doesn't use them.

The invariants of `Account` read a property that changes. This needs versions of the C#V analyzer and of the verification package that support invariants over mutable state (C-Sharp-V/CawdTranslation#87).

Before implementing the demo, check the final specification for any difference with the proposal.

The verification knows the values of `Money.Cent` and `Money.CentsPerUnit`: the translation gives a `static readonly` field of these types, initialized with constants and members that read no state, in a class without static constructor, the value of its initializer. `Money` must therefore not have a static constructor.

## Solution Layout

The Demo solution is in the `Demo` folder, with one project per demo, as described in the [sensor demo specification](Sensor-Demo-Specification.md#solution-layout). This demo adds:

```
Demo/
    Doc/
        Bank-Demo-Specification.md
    Bank/
        Bank.csproj
        Money.cs
        Account.cs
        README.md
```

The `Bank` project has the same settings, package references and configurations as the `Sensor` project, and also references the `dlebansais.MpfrDotNet` package. The demo builds and verifies on any platform, and runs on Windows and Linux, on x64 only. On Linux, the GMP and MPFR libraries must be installed separately, for example with `sudo apt install libgmp10 libmpfr6`. The README states this.

The namespace is `CSharpV.Demo.Bank`. The types are `public`.

## Failing Variants

As in the other demos, some members have a failing variant, compiled only when the `SHOW_FAILURES` symbol is defined, with `#if SHOW_FAILURES` around the variant and `#else` around the correct version. The reader builds the `Verification` configuration with `-p:DefineConstants=SHOW_FAILURES` to see the errors. Each variant has a comment, a full sentence, that states the bug and why the verification finds it. Each failing variant replaces a different member, so that all of them are compiled together.

## Conditions

The conditions below are written in C#. In the documentation comments, `&&` and `<` are escaped as `&amp;&amp;` and `&lt;`. The contract tags are in the default order: preconditions, then `<nothrow>`, then postconditions. Every member has the `<nothrow>` tag.

The comparisons with zero use `Sign`, as in `amount.Sign > 0`, which reads as a test of the sign. MpfrDotNet 1.1.1 also has comparison operators with a `long` operand, so `amount > 0` compiles too; the demo keeps `Sign` for zero, and uses the operators with a `long` elsewhere, as in the postcondition of `Percent`.

## Types

### Money

A static class with the constants and the rules of amounts of money.

| Member | Preconditions | Postconditions |
|--------|---------------|----------------|
| `static readonly mpq_t Cent` | | 1/100, created with `new(1, 100UL)`. |
| `static readonly mpq_t CentsPerUnit` | | 100, created with `new(100)`. |
| `static mpz_t Floor(mpq_t value)` | None. Pure. | |
| `static bool IsWholeCents(mpq_t amount)` | None. Pure. | |
| `static mpq_t RoundDownToCents(mpq_t amount)` | None. Pure. | `IsWholeCents(result)`<br>`result <= amount`<br>`amount - result < Cent` |
| `static mpq_t Percent(long value)` | None. | `result * CentsPerUnit == value` |

`Floor` returns `value.GetNumerator().Quotient(value.GetDenominator(), Rounding.TowardNegativeInfinity)`: the largest integer not above the value. The denominator is positive, so the quotient rounded toward negative infinity is Dafny's Euclidean division, whose properties Dafny knows.

`IsWholeCents` returns `amount * CentsPerUnit == Floor(amount * CentsPerUnit)`: the amount in cents is an integer. The `mpq_t` is on the left, since MpfrDotNet compares an `mpq_t` with an `mpz_t`, and not the opposite.

The parameters of `Floor`, `IsWholeCents` and `RoundDownToCents` are not nullable and they have no precondition, since a pure method cannot check its argument: the verification reports a call with an argument that can be `null`.

`RoundDownToCents` returns `new mpq_t(Floor(amount * CentsPerUnit)) / CentsPerUnit`. The postconditions state the three properties of a rounding down: the result is in whole cents, it is not above the amount, and it is less than a cent below. They follow from the properties of the Euclidean division. It must be pure: the verification assumes that a call of any other method can change every balance, and `PayInterest` calls it before it changes the balance.

`Percent` returns `new mpq_t(value, 100UL)`. It exists to give rates exactly, such as `Money.Percent(3)` for 3%.

Failing variant of `Percent`: it returns `value * 0.01`, with the `long` converted to `mpq_t` explicitly and the literal converted implicitly. The literal `0.01` is not 1/100, but the nearest `double`, 0.01000000000000000020816681711721685…, so the postcondition fails. The comment explains that the conversion from `double` is exact, but the `double` is not.

### Account

A bank account, whose operations change the balance.

Invariants:
+ `Balance.Sign >= 0`: the balance is never negative.
+ `Money.IsWholeCents(Balance)`: the balance is always a whole number of cents.

The invariants read a property that changes. They are supported because only the code of `Account` can write it: its `set` accessor is `private`. The verification checks the invariants in each member that assigns `Balance`, and assumes them everywhere else.

| Member | Preconditions | Postconditions |
|--------|---------------|----------------|
| `Account(mpq_t balance)` | `balance is not null`, `ArgumentNullException`.<br>`balance.Sign >= 0`, `ArgumentOutOfRangeException`.<br>`Money.IsWholeCents(balance)`, `ArgumentException`. | `Balance == balance` |
| `mpq_t Balance { get; private set; }` | | |
| `void Deposit(mpq_t amount)` | `amount is not null`, `ArgumentNullException`.<br>`amount.Sign > 0`, `ArgumentOutOfRangeException`.<br>`Money.IsWholeCents(amount)`, `ArgumentException`. | `Balance == old Balance + amount` |
| `void Withdraw(mpq_t amount)` | `amount is not null`, `ArgumentNullException`.<br>`amount.Sign > 0`, `ArgumentOutOfRangeException`.<br>`amount <= Balance`, `ArgumentOutOfRangeException`.<br>`Money.IsWholeCents(amount)`, `ArgumentException`. | `Balance == old Balance - amount` |
| `void PayInterest(mpq_t rate)` | `rate is not null`, `ArgumentNullException`.<br>`rate.Sign >= 0`, `ArgumentOutOfRangeException`. | `Balance >= old Balance`<br>`Balance <= old Balance + (old Balance * rate)`<br>`old Balance + (old Balance * rate) - Balance < Money.Cent` |
| `static void Transfer(Account from, Account to, mpq_t amount)` | `from is not null`, `to is not null` and `amount is not null`, each with `ArgumentNullException`.<br>`from != to`, `ArgumentException`.<br>`amount.Sign > 0`, `ArgumentOutOfRangeException`.<br>`amount <= from.Balance`, `ArgumentOutOfRangeException`.<br>`Money.IsWholeCents(amount)`, `ArgumentException`. | `from.Balance == old from.Balance - amount`<br>`to.Balance == old to.Balance + amount`<br>`from.Balance + to.Balance == old from.Balance + old to.Balance` |

The members check each precondition with `ArgumentNullException.ThrowIfNull`, or with an `if` and a `throw` of the exception given by its `cref`.

Why the constructor: the invariants must be established when the account is created, and the balance is validated with conditions that involve the `Money` rules.

`Deposit` and `Withdraw` add the amount to the balance, or subtract it. Their verification needs a property of whole cents: the sum and the difference of two amounts in whole cents are in whole cents. It follows from `IsWholeCents` and from the floor of an integer value, which is that value, but Dafny doesn't find the step alone. Each member states it with a `Debug.Assert` immediately before the assignment, after the argument checks, in this exact form:

```cs
// Deposit.
Debug.Assert((Balance + amount) * Money.CentsPerUnit == Money.Floor(Balance * Money.CentsPerUnit) + Money.Floor(amount * Money.CentsPerUnit));
Balance += amount;

// Withdraw.
Debug.Assert((Balance - amount) * Money.CentsPerUnit == Money.Floor(Balance * Money.CentsPerUnit) - Money.Floor(amount * Money.CentsPerUnit));
Balance -= amount;
```

The verification proves each assertion, then uses it: the new balance, in cents, is the sum or the difference of two integers. Each assertion has a comment that explains this. Without them, the verification of `Deposit` and `Withdraw` times out. `Account.cs` has `using System.Diagnostics;`.

`PayInterest` computes the interest exactly, as `Balance * rate`, rounds it down with `Money.RoundDownToCents`, and adds the result to the balance. Its postconditions state that the account receives the interest, rounded down by less than a cent. The rounding is what keeps the balance in whole cents. As in `Deposit`, a `Debug.Assert` gives the intermediate step:

```cs
mpq_t RoundedInterest = Money.RoundDownToCents(Balance * rate);
Debug.Assert((Balance + RoundedInterest) * Money.CentsPerUnit == Money.Floor(Balance * Money.CentsPerUnit) + Money.Floor(RoundedInterest * Money.CentsPerUnit));
Balance += RoundedInterest;
```

`Transfer` is static: it involves two accounts. It checks its arguments, states the assertions of `Withdraw` for `from` and of `Deposit` for `to`, then assigns both balances. It doesn't call `Withdraw` and `Deposit`: the verification would no longer know the balance of one account after the call on the other, since the postconditions say nothing of other accounts. The accounts must be different, otherwise the first two postconditions would be false. The third postcondition, the conservation of the total, follows from the first two: the README points out that it is exact, with no tolerance, which no `double` implementation could guarantee.

Failing variants:
+ `Withdraw` without the precondition `amount <= Balance` and its check. The verification reports that the invariant on the sign of the balance may not hold.
+ `PayInterest` without the rounding: it executes `Balance += Balance * rate;`. The verification reports that the invariant `Money.IsWholeCents(Balance)` may not hold. The comment gives an example: a balance of 0.01 with a rate of 3% gives 0.0103.

## Expected Results

| Build | Result |
|-------|--------|
| `Verification` configuration | The verification succeeds, with no error. |
| `Verification` configuration with `SHOW_FAILURES` | The verification fails, with errors in `Money.Percent`, `Account.Withdraw` and `Account.PayInterest`, and no other error. |

The README lists the failing variants and the error each one produces, once the implementation gives their exact text.

## Comparison With Other Types

The README has a short section that compares the three ways to represent money, with the same `PayInterest` method, to explain the choice of `mpq_t`:
+ With `double`, the interest is rounded at each operation, the conservation of the total in `Transfer` is false in general, and the postconditions can only state inequalities.
+ With `long` cents, the amounts are exact, but each addition needs a precondition against overflow, and the exact interest cannot be represented before it is rounded.
+ With `mpq_t`, every intermediate amount is exact, there is no overflow, and the only rounding is the one the code writes, whose error is stated by a postcondition.

## Out Of Scope

+ Currencies and conversions between them.
+ Overdrafts and negative balances.
+ Rounding modes other than rounding down, such as rounding half to even. They are possible with `Floor`, and could be added as a variation.
+ Formatting and parsing amounts.
