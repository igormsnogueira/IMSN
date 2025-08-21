using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserService.Application.Features.Users.Commands.CreateUser;
using UserService.Application.Features.Users.Dtos;
using UserService.Application.Features.Users.Queries;

namespace UserService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        public UserController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(Guid id)
        {
            var query = new GetUserByIdQuery(id);
            var userDto = await _mediator.Send(query);
            if (userDto == null)
            {
                return NotFound();
            }

            return Ok(userDto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequestDto requestDto)
        {
            if (requestDto.Password != requestDto.PasswordConfirmation)
            {
                return BadRequest("Password and password confirmation do not match.");
            }

            var command = _mapper.Map<CreateUserCommand>(requestDto);

            try
            {
                var userId = await _mediator.Send(command);
                return StatusCode(201, new { id = userId });
                //  return CreatedAtAction(nameof(GetUser), new { id = userId }, new { id = userId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }
    }
}
