using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountService.Application.Commands.WithdrawMoney
{
    public class WithdrawMoneyCommand : IRequest<bool>
    {
        public Guid AccountId { get; set; }
        public decimal Amount { get; set; }

        public WithdrawMoneyCommand(Guid accountId, decimal amount)
        {
            AccountId = accountId;
            Amount = amount;
        }
    }
}
