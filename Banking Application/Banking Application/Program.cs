using System;
using System.Collections.Generic;

namespace Banking_Application
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Greeting();

            List<BankAccount> accounts = new List<BankAccount>();

            bool istrue = true;

            while (istrue)
            {
                Console.Clear();
                Menu();

                int options;

                while (!int.TryParse(Console.ReadLine(), out options))
                {
                    Console.WriteLine("Invalid input! Enter a number:");
                }

                switch (options)
                {
                    case 1:
                        Console.Clear();

                        Console.Write("Enter your name: ");
                        string name = Console.ReadLine();

                        Console.Write("Enter opening balance: ");
                        decimal balance;

                        while (!decimal.TryParse(Console.ReadLine(), out balance))
                        {
                            Console.WriteLine("Invalid balance! Enter again:");
                        }

                        BankAccount newAccount = new BankAccount(name, balance);

                        
                        Console.WriteLine($"Generated Account Number: {newAccount.AccountNumber}");

                        accounts.Add(newAccount);

                        Console.WriteLine("Account created successfully!");
                        Console.ReadKey();
                        break;

                    case 2:
                        Console.Clear();

                        BankAccount viewAccount = GetAccount(accounts);

                        if (viewAccount != null)
                        {
                            viewAccount.ShowDetails();
                        }
                        else
                        {
                            Console.WriteLine("Account not found!");
                        }

                        Console.WriteLine("Press any key...");
                        Console.ReadKey();
                        break;

                    case 3:
                        Console.Clear();

                        BankAccount balanceAccount = GetAccount(accounts);

                        if (balanceAccount != null)
                        {
                            Console.WriteLine($"Balance: {balanceAccount.Balance:F2}");
                        }
                        else
                        {
                            Console.WriteLine("Account not found!");
                        }

                        Console.WriteLine("Press any key...");
                        Console.ReadKey();
                        break;

                    case 4:
                        Console.Clear();

                        BankAccount depAccount = GetAccount(accounts);

                        if (depAccount != null)
                        {
                            Console.Write("Enter deposit amount: ");

                            decimal amount;

                            while (!decimal.TryParse(Console.ReadLine(), out amount))
                            {
                                Console.WriteLine("Invalid amount! Enter again:");
                            }

                            depAccount.Deposit(amount);
                        }
                        else
                        {
                            Console.WriteLine("Account not found!");
                        }

                        Console.ReadKey();
                        break;

                    case 5:
                        Console.Clear();

                        BankAccount withdrawAccount = GetAccount(accounts);

                        if (withdrawAccount != null)
                        {
                            Console.Write("Enter withdrawal amount: ");

                            decimal wdAmount;

                            while (!decimal.TryParse(Console.ReadLine(), out wdAmount))
                            {
                                Console.WriteLine("Invalid amount! Enter again:");
                            }

                            bool success = withdrawAccount.Withdraw(wdAmount);

                            if (success)
                            {
                                Console.WriteLine("Withdraw successful!");
                                Console.WriteLine($"Balance: {withdrawAccount.Balance:F2}");
                            }
                            else
                            {
                                Console.WriteLine("Insufficient balance or invalid amount!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Account not found!");
                        }

                        Console.WriteLine("Press any key...");
                        Console.ReadKey();
                        break;

                    case 6:
                        Console.Clear();

                        BankAccount transactionAccount = GetAccount(accounts);

                        if (transactionAccount != null)
                        {
                            transactionAccount.ShowTransactions();
                        }
                        else
                        {
                            Console.WriteLine("Account not found!");
                        }

                        Console.WriteLine("Press any key...");
                        Console.ReadKey();
                        break;

                    case 7:
                        Console.WriteLine("Thank you for banking with us!");
                        istrue = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        Console.WriteLine("Press any key...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static BankAccount FindAccount(List<BankAccount> accounts, string accNumber)
        {
            foreach (BankAccount account in accounts)
            {
                if (account.AccountNumber == accNumber)
                {
                    return account;
                }
            }

            return null;
        }

        static BankAccount GetAccount(List<BankAccount> accounts)
        {
            Console.Write("Enter account number: ");
            string accNumber = Console.ReadLine();

            return FindAccount(accounts, accNumber);
        }

        static void Greeting()
        {
            Console.WriteLine("          American Bank");
            Console.WriteLine("==================================");
            Console.WriteLine("     Welcome to American Bank!");
            Console.WriteLine("==================================");
        }

        static void Menu()
        {
            Console.WriteLine("1) Create Account\n2) View Account\n3) Check Balance\n4) Deposit\n5) Withdraw\n6) View Transactions\n7) Exit");
            Console.WriteLine("Choose an option...");
        }
    }
}