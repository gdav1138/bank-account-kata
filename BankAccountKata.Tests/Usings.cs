global using Xunit;
global using FluentAssertions;

using static BankAccountKata.BankAccountKata;

public class AccountServicesTest
{
    [Fact]
    public void AddTwoHundred_BalanceUpdates()
    {
        var account = new Account();

        var accountService = new AccountService(account);

        accountService.Deposit(200);

        decimal result = account.Balance;

        Assert.Equal(200, result);

    }

    [Fact]
    public void SubtractTwoHundred_BalanceUpdatesToZero()
    {
        var account = new Account();

        var accountService = new AccountService(account);

        accountService.Deposit(200);
        accountService.Withdraw(200);

        decimal result = account.Balance;

        Assert.Equal(0, result);
    }
}