using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountService.Domain.Events
{
    public class MoneyWithdrawnEvent
    {
        public Guid AccountId { get; }
        public decimal Amount { get; }
        public DateTime OccurredOn { get; }

        public MoneyWithdrawnEvent(Guid accountId, decimal amount)
        {
            AccountId = accountId;
            Amount = amount;
            OccurredOn = DateTime.UtcNow;
        }
    }
}
