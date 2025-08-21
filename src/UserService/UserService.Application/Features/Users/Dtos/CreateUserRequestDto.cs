using System;

namespace UserService.Application.Features.Users.Dtos;

public class CreateUserRequestDto
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string DocumentNumber { get; set; }
    public string Password { get; set; }
    public string PasswordConfirmation { get; set; } 
    public AddressRequestDto Address { get; set; }
}
