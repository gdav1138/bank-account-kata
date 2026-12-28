using System.Transactions;

namespace BankAccountKata;

public class BankAccountKata
{
    public interface IAccountService
    {
        void Deposit(int amount);
        void Withdraw(int amount);
        void PrintStatement();
    }
}