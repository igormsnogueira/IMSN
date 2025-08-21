using MediatR;


namespace AccountService.Application.Commands.DepositMoney
{
    public class DepositMoneyCommand : IRequest<bool>
    {
        public Guid AccountId { get; set; }
        public decimal Amount { get; set; }
        public DepositMoneyCommand(Guid accountId, decimal amount)
        {
            AccountId = accountId;
            Amount = amount;
        }
    }
}
