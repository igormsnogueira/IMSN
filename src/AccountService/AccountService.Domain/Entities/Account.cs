using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccountService.Domain.Enums;

namespace AccountService.Domain.Entities
{
    public class Account
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public AccountType Type { get; set; }
        public AccountStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }

       // public ICollection<Transaction> Transactions { get; set; }

        public Account(Guid userId, AccountType type)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            Balance = 0;
            Type = type;
            Status = AccountStatus.Active;
            CreatedAt = DateTime.UtcNow;

            var accountNumber = Guid.NewGuid();
            AccountNumber = accountNumber.ToString("N").Substring(0, 8).ToUpper(); //8 characters and upper case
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
