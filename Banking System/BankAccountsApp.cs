using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banking_System
{
    public class BankAccountsApp
    {
        public string Owner { get; set; }
        public Guid AccountNumber { get; set; }
        public decimal Balance { get; private set; }

        //constructor that accepts the owner's name as a parameter
        public BankAccountsApp(string owner)
        {
            Owner = owner;
            AccountNumber = Guid.NewGuid();
            Balance = 0;

        }

        public string Deposit(decimal amount)
        {
            if (amount <= 0)
                return "You can not deposit $" + amount;
            if (amount > 20000)
                return "AML Deposit Limit Reached.";

            Balance += amount;
            return "You have deposited $" + amount + " to " + Owner + "'s account.";
        }

        public string Withdraw(decimal amount)
        {
            if (amount <= 0)
                return "You can not withdraw $" + amount;
            if (amount > Balance)
                return "You don't have enough balance";

            Balance -= amount;
            return "You have withdraw $" + amount + " to " + Owner + "'s account.";
        }
    }

    public class SavingsAccount : BankAccountsApp
    {
        public decimal InterestRate { get; set; }
        public SavingsAccount(string owner, decimal interestRate):base(owner)
        {
            InterestRate = interestRate;
        }
    }

}
