using System;
using MediatR;
using UserService.Application.Features.Users.Dtos;

namespace UserService.Application.Features.Users.Queries;

public class GetUserByIdQuery : IRequest<UserDto?>
{
    public Guid Id { get; set; }

    public GetUserByIdQuery(Guid id)
    {
        Id = id;
    }
}
