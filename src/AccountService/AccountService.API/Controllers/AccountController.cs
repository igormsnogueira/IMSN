using AccountService.Application.Commands.DepositMoney;
using AccountService.Application.Commands.WithdrawMoney;
using AccountService.Application.DTOs;
using AccountService.Application.Queries.GetBalance;
using AccountService.Domain.Entities;
using AccountService.Domain.Enums;
using AccountService.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AccountService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IAccountRepository _accountRepository;

        public AccountController(IMediator mediator, IAccountRepository accountRepository)
        {
            _mediator = mediator;
            _accountRepository = accountRepository;
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAccount(Guid id)
        {
            Account account = await _accountRepository.GetByIdAsync(id);
            if (account == null) return NotFound();
            return Ok(account);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAccount([FromQuery] string accountType)
        {
            AccountType type = AccountType.Checking;
            if (accountType == "savings") {
                type = AccountType.Savings;
            } 
            Account account = new Account(Guid.NewGuid(), type);
            await _accountRepository.AddAsync(account);
            return Ok();
        }
        
        [HttpPost("deposit")]
        public async Task<IActionResult> Deposit([FromBody] DepositRequestDto request)
        {
            var command = new DepositMoneyCommand(request.AccountId, request.Amount);
            var result = await _mediator.Send(command);
            if (!result) return BadRequest("Deposit failed.");
            return Ok("Deposit successful.");
        }

        [HttpPost("withdraw")]
        public async Task<IActionResult> Withdraw([FromBody] WithdrawRequestDto request)
        {
            var command = new WithdrawMoneyCommand(request.AccountId,request.Amount);
            var result = await _mediator.Send(command);
            if (!result) return BadRequest("Withdraw Failed");
            return Ok("Withdraw successful.");
        }
        [HttpGet("{accountId}/balance")]
        public async Task<IActionResult> GetBalance(Guid accountId)
        {
            var query = new GetBalanceQuery(accountId);
            var balance = await _mediator.Send(query);
            if (balance == null) return NotFound();
            return Ok(balance);
        }
    }
}
