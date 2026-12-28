using System;
using System.Collections.Generic;
using System.Text;

namespace BankAccountKata;

public class Account
{
    public decimal Balance { get; private set; }
    private readonly List<Transaction> _transactions = new();
    public IReadOnlyList<Transaction> Transactions => _transactions;

    public void DepositTransaction(int amount)
    {
        Balance += amount;
        _transactions.Add(new Transaction(DateTime.Now, amount, Balance));
    }

    public void WithdrawTransaction(int amount)
    {
        Balance -= amount;
        _transactions.Add(new Transaction(DateTime.Now, -amount, Balance));
    }
}