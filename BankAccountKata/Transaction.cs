using System;
using System.Collections.Generic;
using System.Text;

namespace BankAccountKata;

public class Transaction
{
    public DateTime Date { get; }
    public int Amount { get; }
    public decimal Balance { get; }

    public Transaction(DateTime date, int amount, decimal balance)
    {
        Date = date;
        Amount = amount;
        Balance = balance;
    }
}
