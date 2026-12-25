# Bank Account Demo

This demo shows what the C#V verification brings to code that handles money with exact rational numbers, the `mpq_t` type of MpfrDotNet: the verification reasons on the exact amounts the code computes.

+ `Money` holds the rules of amounts: whole cents, rounding down to cents, and exact percentages.
+ `Account` is an account whose balance changes, but is never negative and always a whole number of cents.

## Requirements

The demo builds and verifies on any platform, and runs on Windows and Linux, on x64 only. On Linux, the GMP and MPFR libraries must be installed separately, for example with `sudo apt install libgmp10 libmpfr6`.

## Building

| Command | Result |
|---------|--------|
| `dotnet build -c Verification -p:Platform=x64` | The verification succeeds, with no error. |
| `dotnet build -c Verification -p:Platform=x64 -p:DefineConstants=SHOW_FAILURES` | The verification fails, with errors in `Money.Percent`, `Account.Withdraw` and `Account.PayInterest`, and no other error. |

The `Debug` and `Release` configurations build the code without verifying it.

## Invariants Of A Balance That Changes

`Account` has two invariants on `Balance`, a property with a `private` `set` accessor: the balance is never negative, and it is a whole number of cents. Only the code of `Account` can change the balance, and the verification checks that each member that does so keeps the invariants. The rest of the program relies on them: any account, at any time, has a valid balance, and no caller has to test it.

In the postconditions, `old Balance` is the balance when the method is called. `Balance == old Balance + amount` states exactly what `Deposit` changes.

## Exact Amounts

`Account.Transfer` moves an amount from one account to another. Its last postcondition states that the total is unchanged, exactly, with no tolerance: no `double` implementation could guarantee it. The two accounts must be different, since a transfer from an account to itself would not change its balance, against the other postconditions.

`Transfer` assigns the two balances itself instead of calling `Withdraw` and `Deposit`. The verification knows of a call only what the postconditions state, and those of `Withdraw` say nothing of the balance of another account. For the same reason, `Money.RoundDownToCents`, called by `PayInterest`, is a single expression: the verification then knows that it changes nothing.

`Account.PayInterest` computes the interest exactly, then rounds it down to whole cents with `Money.RoundDownToCents`. Its postconditions state that the account receives the interest, rounded down by less than a cent. The rounding is what keeps the balance in whole cents, and the verification checks it.

`Deposit`, `Withdraw`, `PayInterest` and `Transfer` use `Debug.Assert` to give the verification an intermediate step: the new balance, in cents, is the sum or the difference of two integers.

## Comparison With Other Types

+ With `double`, the interest is rounded at each operation, the conservation of the total in `Transfer` is false in general, and the postconditions can only state inequalities.
+ With `long` cents, the amounts are exact, but each addition needs a precondition against overflow, and the exact interest cannot be represented before it is rounded.
+ With `mpq_t`, every intermediate amount is exact, there is no overflow, and the only rounding is the one the code writes, whose error is stated by a postcondition.

## Failing Variants

Build with `-p:DefineConstants=SHOW_FAILURES` to compile them instead of the correct versions.

| Member | Variant | Error |
|--------|---------|-------|
| `Money.Percent` | `return (mpq_t)value * 0.01;`: the literal `0.01` is the nearest `double`, not 1/100. | `CAWD9001: a postcondition could not be proved on this return path`, on `result * CentsPerUnit == value`. |
| `Account.Withdraw` | Without the precondition `amount <= Balance` and its check. | `CAWD9001: assertion might not hold`, on the name of the method, which breaks the invariant `Balance.Sign >= 0`. |
| `Account.PayInterest` | `Balance += Balance * rate;`, without the rounding. | `CAWD9001: assertion might not hold`, on the name of the method, which breaks the invariant `Money.IsWholeCents(Balance)`. |
