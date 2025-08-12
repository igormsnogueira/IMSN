using AccountService.Application.Messaging;
using AccountService.Domain.Events;
using AccountService.Domain.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountService.Application.Commands.WithdrawMoney
{
    public class WithdrawMoneyCommandHandler : IRequestHandler<WithdrawMoneyCommand,bool>
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IEventPublisher _eventPublisher;

        public WithdrawMoneyCommandHandler(IAccountRepository accountRepository, IEventPublisher eventPublisher)
        {
            _accountRepository = accountRepository;
            _eventPublisher = eventPublisher;
        }

        public async Task<bool> Handle(WithdrawMoneyCommand command, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByIdAsync(command.AccountId);
            if (account == null) return false;

            try
            {
                account.Withdraw(command.Amount);
            }
            catch
            {
                return false;
            }
            
            await _accountRepository.UpdateAsync(account);

            var @event = new MoneyDepositedEvent(account.Id, command.Amount);
            await _eventPublisher.PublishAsync(@event);

            return true;
        }
    }
}
