using System;
using System.Collections.Generic;

namespace Banking_Application
{
    class BankAccount
    {
        public string AccountHolder { get; private set; }
        public string AccountNumber { get; private set; }
        public decimal Balance { get; private set; }

        private List<string> transactions = new List<string>();

        private static int lastAccountNumber = 1000;

        public BankAccount(string name, decimal balance)
        {
            AccountHolder = name;
            AccountNumber = GenerateAccountNumber();

            Balance = balance >= 0 ? balance : 0;

            transactions.Add($"Account created with opening balance: {Balance:F2}");
        }

        private static string GenerateAccountNumber()
        {
            lastAccountNumber++;
            return $"ACC{lastAccountNumber}";
        }

        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;

                string message = $"Deposited: {amount:F2}";
                transactions.Add(message);

                Console.WriteLine("Deposited Successfully!");
                Console.WriteLine($"New Balance: {Balance:F2}");
            }
            else
            {
                Console.WriteLine("Invalid deposit amount!");
            }
        }

        public bool Withdraw(decimal amount)
        {
            if (amount <= 0 || amount > Balance)
            {
                return false;
            }

            Balance -= amount;

            string message = $"Withdrawn: {amount:F2}";
            transactions.Add(message);

            return true;
        }

        public void ShowDetails()
        {
            Console.WriteLine("=== Account Details ===");
            Console.WriteLine($"Account Holder : {AccountHolder}");
            Console.WriteLine($"Account Number : {AccountNumber}");
            Console.WriteLine($"Balance        : {Balance:F2}");
        }

        public void ShowTransactions()
        {
            Console.WriteLine("=== Transaction History ===");

            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions yet.");
                return;
            }

            foreach (string transaction in transactions)
            {
                Console.WriteLine(transaction);
            }
        }
    }
}