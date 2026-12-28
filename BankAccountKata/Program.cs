using BankAccountKata;
using static BankAccountKata.BankAccountKata;

Account testAccount = new Account();
AccountService accountService = new AccountService(testAccount);
AccountInterface accountInterface = new AccountInterface();

accountInterface.Menu();


