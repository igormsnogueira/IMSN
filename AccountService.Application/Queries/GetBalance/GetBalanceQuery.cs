using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountService.Application.Queries.GetBalance
{
    public class GetBalanceQuery : IRequest<decimal?>
    {
        public Guid AccountId{ get; set; }

        public GetBalanceQuery(Guid accountId) {
            AccountId = accountId;
        }
    }
}
