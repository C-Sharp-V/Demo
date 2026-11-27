# Bank Account Demo

This demo shows what the C#V verification brings to code that handles money with exact rational numbers, the `mpq_t` type of MpfrDotNet: the verification reasons on the exact amounts the code computes.

+ `Money` holds the rules of amounts: whole cents, rounding down to cents, and exact percentages.
+ `Account` is an immutable account whose balance is never negative and always a whole number of cents.

## Requirements

The demo builds and verifies on any platform, and runs on Windows and Linux, on x64 only. On Linux, the GMP and MPFR libraries must be installed separately, for example with `sudo apt install libgmp10 libmpfr6`.

## Building

| Command | Result |
|---------|--------|
| `dotnet build -c Verification -p:Platform=x64` | The verification succeeds, with no error. |
| `dotnet build -c Verification -p:Platform=x64 -p:DefineConstants=SHOW_FAILURES` | The verification fails, with errors in `Money.Percent`, `Account.Withdraw` and `Account.PayInterest`, and no other error. |

The `Debug` and `Release` configurations build the code without verifying it.

## Exact Amounts

`Account.Transfer` withdraws from one account and deposits to the other. Its last postcondition states that the total is unchanged, exactly, with no tolerance: no `double` implementation could guarantee it.

`Account.PayInterest` computes the interest exactly, then rounds it down to whole cents with `Money.RoundDownToCents`. Its postconditions state that the account receives the interest, rounded down by less than a cent. The rounding is what keeps the balance in whole cents, and the verification checks it.

`Deposit`, `Withdraw` and `PayInterest` each have a `Debug.Assert` that gives the verification an intermediate step: the new balance, in cents, is the sum or the difference of two integers.

## Comparison With Other Types

+ With `double`, the interest is rounded at each operation, the conservation of the total in `Transfer` is false in general, and the postconditions can only state inequalities.
+ With `long` cents, the amounts are exact, but each addition needs a precondition against overflow, and the exact interest cannot be represented before it is rounded.
+ With `mpq_t`, every intermediate amount is exact, there is no overflow, and the only rounding is the one the code writes, whose error is stated by a postcondition.

## Failing Variants

Build with `-p:DefineConstants=SHOW_FAILURES` to compile them instead of the correct versions.

| Member | Variant | Error |
|--------|---------|-------|
| `Money.Percent` | `return (mpq_t)value * 0.01;`: the literal `0.01` is the nearest `double`, not 1/100. | `CAWD9001: a postcondition could not be proved on this return path`, on `result * CentsPerUnit == value`. |
| `Account.Withdraw` | Without the precondition `amount <= Balance` and its check. | `CAWD9001: a precondition for this call could not be proved`, on the precondition `balance.Sign >= 0` of the constructor. |
| `Account.PayInterest` | `return new(Balance + (Balance * rate));`, without the rounding. | `CAWD9001: a precondition for this call could not be proved`, on the precondition `Money.IsWholeCents(balance)` of the constructor. |
