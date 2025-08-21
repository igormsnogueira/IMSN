using System;

namespace UserService.Domain.Interfaces;

public interface IUnitOfWork
{
    public IUserRepository Users { get; }
    Task<int> SaveAsync();
}
