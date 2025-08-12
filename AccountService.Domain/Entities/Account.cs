using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountService.Domain.Entities
{
    public class Account
    {
        public Guid Id { get; private set; }
        public string OwnerName { get; private set; }
        public decimal Balance { get; private set; }

        public Account(Guid id, string ownerName)
        {
            Id = id;
            OwnerName = ownerName;
            Balance = 0;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Deposit amount must be positive.");
            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Withdraw amount must be positive.");
            if (amount > Balance) throw new InvalidOperationException("Account does not have sufficient balance to withdraw this amount");

            Balance -= amount;
        }
    }
}
