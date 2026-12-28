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
}