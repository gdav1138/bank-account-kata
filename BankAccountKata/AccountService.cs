using System;
using System.Collections.Generic;
using System.Text;
using static BankAccountKata.BankAccountKata;

namespace BankAccountKata;

public class AccountService : IAccountService
{
    private readonly Account _account;

    public AccountService(Account account)
    {
        _account = account;
    }

    public void Deposit(int amount)
    {
        _account.DepositTransaction(amount);
    }

    public void Withdraw(int amount)
    {
        _account.WithdrawTransaction(Math.Abs(amount));
    }

    public void PrintStatement()
    {
        Console.WriteLine("Transaction History: ");
        foreach (var t in _account.Transactions)
        {
            Console.WriteLine($"Date: {t.Date}, Transaction: {t.Amount}, Balance: {t.Balance}.");
        }
    }
}
