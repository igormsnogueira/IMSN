using AccountService.Domain.Interfaces;
using MediatR;


namespace AccountService.Application.Commands.DepositMoney
{
    public class DepositMoneyCommandHandler : IRequestHandler<DepositMoneyCommand,bool>
    {
        private readonly IAccountRepository _accountRepository;
        public DepositMoneyCommandHandler(IAccountRepository accountRepository) {
            _accountRepository = accountRepository;
        }

        public async Task<bool> Handle(DepositMoneyCommand request, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByIdAsync(request.AccountId);
            if (account == null) return false;

            account.Deposit(request.Amount);
            await _accountRepository.UpdateAsync(account);

            return true;
        }
    }
}
