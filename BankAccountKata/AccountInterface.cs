using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;
using static BankAccountKata.BankAccountKata;

namespace BankAccountKata
{
    internal class AccountInterface : IAccountInterface
    {
        Account testAccount = new Account();

        public void Menu()
        {
            AccountService accountService = new AccountService(testAccount);
            bool quit = false;

            while (!quit)
            {
                Console.WriteLine("\nThe following options are available:");
                Console.WriteLine("1. Deposit");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. Print Statement.");
                Console.WriteLine("4. Quit");
                Console.Write("Please make a selection: ");
                string input = Console.ReadLine();

                int.TryParse(input, out int response);

                switch (response)
                {
                    case 1: 
                        Console.Write("\nEnter the amount you wish to deposit: ");
                        string amt = Console.ReadLine();

                        if (int.TryParse(amt, out int result))
                        {
                            if (result < 0)
                            {
                                Console.WriteLine("Deposit must be greater than zero. Please try again.");
                                goto case 1;
                            }
                            
                            accountService.Deposit(result);
                        } 
                        else
                        {
                            Console.WriteLine("Invalid entry, returning to main menu.\n");
                        }
                        break;
                    case 2:
                        Console.Write("\nEnter the amount you wish to withdraw: ");
                        amt = Console.ReadLine();

                        if (int.TryParse(amt, out result))
                        {
                            if (testAccount.Balance - Math.Abs(result) < 0)
                            {
                                Console.WriteLine("Insufficient Funds. Please choose a different amount.");
                                goto case 2;
                            }

                            accountService.Withdraw(result);
                        } 
                        else
                        {
                            Console.WriteLine("Invalid entry, returning to main menu.\n");
                        }
                        break;
                    case 3:
                        Console.WriteLine("\nPrinting most recent statement...\n");
                        accountService.PrintStatement();
                        break;
                    case 4:
                        Console.WriteLine("Quitting program...");
                        quit = true;
                        break;
                    default:
                        Console.WriteLine("Please enter a valid response.\n");
                        break;
                }

            }
            

        }
    }
}
