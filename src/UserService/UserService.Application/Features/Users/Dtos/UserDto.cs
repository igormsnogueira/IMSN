using System;
using UserService.Domain.ValueObjects;

namespace UserService.Application.Features.Users.Dtos;

public class UserDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email{ get; set; }
    public string DocumentNumber { get; set; }

    public DateTime CreatedAt { get; set; }

    public Address Address{ get; set; }
}
