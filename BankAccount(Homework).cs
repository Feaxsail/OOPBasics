using System;

namespace OOPBasics
{
    public class BankAccount2
    {
        public string AccountNumber;
        private decimal balance;

        public BankAccount2(string accountNumber)
        {
            this.AccountNumber = accountNumber;
            this.balance = 0;
        }

        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                this.balance += amount;
                Console.WriteLine($"Пополнение на {amount}Р. Текущий баланс: {this.balance}Р");
            }
        }

        public void Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= this.balance)
            {
                this.balance -= amount;
                Console.WriteLine($"Снятие {amount}Р. Текущий баланс: {this.balance}Р");
            }
            else
            {
                Console.WriteLine("Недостаточно средств!");
            }
        }

        public void PrintBalance()
        {
            Console.WriteLine($"Текущий баланс: {this.balance}Р");
        }
    }
}