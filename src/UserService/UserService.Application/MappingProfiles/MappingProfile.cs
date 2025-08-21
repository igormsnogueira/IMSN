using UserService.Application.Features.Users.Commands.CreateUser;
using UserService.Application.Features.Users.Dtos;
using UserService.Domain.ValueObjects;
using AutoMapper;
using UserService.Domain.Entities;

namespace UserService.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<CreateUserRequestDto, CreateUserCommand>();
        CreateMap<AddressRequestDto, AddressDto>();

        CreateMap<AddressDto, Address>();
        CreateMap<User, UserDto>();
    }
}