using System;
using AutoMapper;
using MediatR;
using UserService.Application.Features.Users.Dtos;
using UserService.Application.Features.Users.Queries;
using UserService.Domain.Interfaces;

namespace UserService.Application.Users.Features.Queries;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery,UserDto?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetUserByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<UserDto?> Handle(GetUserByIdQuery query, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetAsync(u => u.Id == query.Id);
        if (user == null)
        {
            return null;
        }

        var userDto = _mapper.Map<UserDto>(user);
        return userDto; 
    }
}
