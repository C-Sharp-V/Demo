namespace CSharpV.Demo.Bank;

using System;
using System.Diagnostics;
using MpirDotNet;

/// <summary>
/// An immutable bank account. Each operation returns a new account.
/// </summary>
/// <invariant condition="Balance.Sign &gt;= 0">The balance is never negative.</invariant>
/// <invariant condition="Money.IsWholeCents(Balance)">The balance is a whole number of cents.</invariant>
public sealed class Account
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Account"/> class.
    /// </summary>
    /// <param name="balance">The balance.</param>
    /// <precondition cref="ArgumentNullException" condition="balance is not null"><paramref name="balance"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentOutOfRangeException" condition="balance.Sign &gt;= 0"><paramref name="balance"/> is not negative.</precondition>
    /// <precondition cref="ArgumentException" condition="Money.IsWholeCents(balance)"><paramref name="balance"/> is a whole number of cents.</precondition>
    /// <nothrow/>
    /// <postcondition condition="Balance == balance">The account is initialized.</postcondition>
    public Account(mpq_t balance)
    {
        ArgumentNullException.ThrowIfNull(balance);

        if (balance.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(balance));

        if (!Money.IsWholeCents(balance))
            throw new ArgumentException("The balance is not a whole number of cents.", nameof(balance));

        Balance = balance;
    }

    /// <summary>
    /// Gets the balance.
    /// </summary>
    /// <nothrow/>
    public mpq_t Balance { get; }

    /// <summary>
    /// Deposits an amount.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The account after the deposit.</returns>
    /// <precondition cref="ArgumentNullException" condition="amount is not null"><paramref name="amount"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentOutOfRangeException" condition="amount.Sign &gt; 0"><paramref name="amount"/> is positive.</precondition>
    /// <precondition cref="ArgumentException" condition="Money.IsWholeCents(amount)"><paramref name="amount"/> is a whole number of cents.</precondition>
    /// <nothrow/>
    /// <postcondition condition="result.Balance == Balance + amount">The amount is added to the balance.</postcondition>
    public Account Deposit(mpq_t amount)
    {
        ArgumentNullException.ThrowIfNull(amount);

        if (amount.Sign <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (!Money.IsWholeCents(amount))
            throw new ArgumentException("The amount is not a whole number of cents.", nameof(amount));

        // The new balance, in cents, is the sum of two integers, so it is a whole number of cents.
        Debug.Assert((Balance + amount) * Money.CentsPerUnit == Money.Floor(Balance * Money.CentsPerUnit) + Money.Floor(amount * Money.CentsPerUnit));
        return new(Balance + amount);
    }

#if SHOW_FAILURES
    // This variant doesn't check that the amount is not above the balance: the balance can become negative, and the precondition of the constructor on its sign doesn't hold.

    /// <summary>
    /// Withdraws an amount.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The account after the withdrawal.</returns>
    /// <precondition cref="ArgumentNullException" condition="amount is not null"><paramref name="amount"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentOutOfRangeException" condition="amount.Sign &gt; 0"><paramref name="amount"/> is positive.</precondition>
    /// <precondition cref="ArgumentException" condition="Money.IsWholeCents(amount)"><paramref name="amount"/> is a whole number of cents.</precondition>
    /// <nothrow/>
    /// <postcondition condition="result.Balance == Balance - amount">The amount is subtracted from the balance.</postcondition>
    public Account Withdraw(mpq_t amount)
    {
        ArgumentNullException.ThrowIfNull(amount);

        if (amount.Sign <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (!Money.IsWholeCents(amount))
            throw new ArgumentException("The amount is not a whole number of cents.", nameof(amount));

        // The new balance, in cents, is the difference of two integers, so it is a whole number of cents.
        Debug.Assert((Balance - amount) * Money.CentsPerUnit == Money.Floor(Balance * Money.CentsPerUnit) - Money.Floor(amount * Money.CentsPerUnit));
        return new(Balance - amount);
    }
#else
    /// <summary>
    /// Withdraws an amount.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The account after the withdrawal.</returns>
    /// <precondition cref="ArgumentNullException" condition="amount is not null"><paramref name="amount"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentOutOfRangeException" condition="amount.Sign &gt; 0"><paramref name="amount"/> is positive.</precondition>
    /// <precondition cref="ArgumentOutOfRangeException" condition="amount &lt;= Balance"><paramref name="amount"/> is not above the balance.</precondition>
    /// <precondition cref="ArgumentException" condition="Money.IsWholeCents(amount)"><paramref name="amount"/> is a whole number of cents.</precondition>
    /// <nothrow/>
    /// <postcondition condition="result.Balance == Balance - amount">The amount is subtracted from the balance.</postcondition>
    public Account Withdraw(mpq_t amount)
    {
        ArgumentNullException.ThrowIfNull(amount);

        if (amount.Sign <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (amount > Balance)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (!Money.IsWholeCents(amount))
            throw new ArgumentException("The amount is not a whole number of cents.", nameof(amount));

        // The new balance, in cents, is the difference of two integers, so it is a whole number of cents.
        Debug.Assert((Balance - amount) * Money.CentsPerUnit == Money.Floor(Balance * Money.CentsPerUnit) - Money.Floor(amount * Money.CentsPerUnit));
        return new(Balance - amount);
    }
#endif

    /// <summary>
    /// Pays interest on the balance, rounded down to a whole number of cents.
    /// </summary>
    /// <param name="rate">The interest rate, such as <c>Money.Percent(3)</c> for 3%.</param>
    /// <returns>The account after the interest is paid.</returns>
    /// <precondition cref="ArgumentNullException" condition="rate is not null"><paramref name="rate"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentOutOfRangeException" condition="rate.Sign &gt;= 0"><paramref name="rate"/> is not negative.</precondition>
    /// <nothrow/>
    /// <postcondition condition="result.Balance &gt;= Balance">The balance doesn't decrease.</postcondition>
    /// <postcondition condition="result.Balance &lt;= Balance + (Balance * rate)">The interest paid is not above the exact interest.</postcondition>
    /// <postcondition condition="Balance + (Balance * rate) - result.Balance &lt; Money.Cent">The interest paid is less than a cent below the exact interest.</postcondition>
    public Account PayInterest(mpq_t rate)
    {
        ArgumentNullException.ThrowIfNull(rate);

        if (rate.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(rate));

#if SHOW_FAILURES
        // This doesn't round the interest: with a balance of 0.01 and a rate of 3%, the new balance is 0.0103, which doesn't meet the precondition Money.IsWholeCents of the constructor.
        return new(Balance + (Balance * rate));
#else
        mpq_t RoundedInterest = Money.RoundDownToCents(Balance * rate);

        // The new balance, in cents, is the sum of two integers, so it is a whole number of cents.
        Debug.Assert((Balance + RoundedInterest) * Money.CentsPerUnit == Money.Floor(Balance * Money.CentsPerUnit) + Money.Floor(RoundedInterest * Money.CentsPerUnit));
        return new(Balance + RoundedInterest);
#endif
    }

    /// <summary>
    /// Transfers an amount from one account to another.
    /// </summary>
    /// <param name="from">The account to withdraw from.</param>
    /// <param name="to">The account to deposit to.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="newFrom">The account withdrawn from, after the transfer.</param>
    /// <param name="newTo">The account deposited to, after the transfer.</param>
    /// <precondition cref="ArgumentNullException" condition="from is not null"><paramref name="from"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentNullException" condition="to is not null"><paramref name="to"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentNullException" condition="amount is not null"><paramref name="amount"/> is not <see langword="null"/>.</precondition>
    /// <precondition cref="ArgumentOutOfRangeException" condition="amount.Sign &gt; 0"><paramref name="amount"/> is positive.</precondition>
    /// <precondition cref="ArgumentOutOfRangeException" condition="amount &lt;= from.Balance"><paramref name="amount"/> is not above the balance of <paramref name="from"/>.</precondition>
    /// <precondition cref="ArgumentException" condition="Money.IsWholeCents(amount)"><paramref name="amount"/> is a whole number of cents.</precondition>
    /// <nothrow/>
    /// <postcondition condition="newFrom.Balance == from.Balance - amount">The amount is withdrawn.</postcondition>
    /// <postcondition condition="newTo.Balance == to.Balance + amount">The amount is deposited.</postcondition>
    /// <postcondition condition="newFrom.Balance + newTo.Balance == from.Balance + to.Balance">The total is unchanged.</postcondition>
    public static void Transfer(Account from, Account to, mpq_t amount, out Account newFrom, out Account newTo)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        ArgumentNullException.ThrowIfNull(amount);

        newFrom = from.Withdraw(amount);
        newTo = to.Deposit(amount);
    }
}
