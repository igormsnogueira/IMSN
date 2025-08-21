using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountService.Application.DTOs
{
    public class DepositRequestDto
    {
        public Guid AccountId { get; set; }
        public decimal Amount { get; set; }
    }
}
