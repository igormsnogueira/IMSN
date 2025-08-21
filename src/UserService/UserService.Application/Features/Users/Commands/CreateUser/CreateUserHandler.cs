using System;
using AutoMapper;
using MediatR;
using UserService.Application.Interfaces;
using UserService.Application.Mapping;
using UserService.Domain.Entities;
using UserService.Domain.Interfaces;
using UserService.Domain.ValueObjects;

namespace UserService.Application.Features.Users.Commands.CreateUser;

public class CreateUserHandler : IRequestHandler<CreateUserCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IMapper _mapper;

    public CreateUserHandler(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(CreateUserCommand command, CancellationToken cancellationToken)
    {
        var userByDocument = await _unitOfWork.Users.GetAsync((u) => u.DocumentNumber == command.DocumentNumber);
        if (userByDocument != null)
        {
            throw new InvalidOperationException($"An user with the document provided ({command.DocumentNumber}) already exists!");
        }

        var userByEmail = await _unitOfWork.Users.GetAsync((u) => u.Email == command.Email);
        if (userByEmail != null)
        {
            throw new InvalidOperationException($"An user with the email provided ({command.Email}) already exists!");
        }

        var (passwordHash, passwordSalt) = _passwordHasher.Hash(command.Password);

        var address = _mapper.Map<Address>(command.Address);
        var newUser = new User(command.Name, command.Email, command.DocumentNumber, passwordHash, passwordSalt, address);

        await _unitOfWork.Users.AddAsync(newUser);
        await _unitOfWork.SaveAsync();

        return newUser.Id;
    }
}
