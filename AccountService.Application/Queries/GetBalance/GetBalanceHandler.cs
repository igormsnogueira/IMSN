using AccountService.Domain.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountService.Application.Queries.GetBalance
{
    public class GetBalanceHandler : IRequestHandler<GetBalanceQuery, decimal?>
    {
        private readonly IAccountRepository _repository;

        public GetBalanceHandler(IAccountRepository repository)
        {
            _repository = repository;
        }

        public async Task<decimal?> Handle(GetBalanceQuery request, CancellationToken cancellationToken)
        {
            var account = await _repository.GetByIdAsync(request.AccountId);
            if (account == null) return null;

            return account.Balance;
        }
    }
}
