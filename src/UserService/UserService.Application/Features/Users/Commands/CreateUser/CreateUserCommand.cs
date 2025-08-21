using System;
using MediatR;
using UserService.Application.Features.Users.Dtos;

namespace UserService.Application.Features.Users.Commands.CreateUser;

public class CreateUserCommand : IRequest<Guid>
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string DocumentNumber { get; set; }
    public string Password { get; set; } 
    public AddressDto Address { get; set; }
}
