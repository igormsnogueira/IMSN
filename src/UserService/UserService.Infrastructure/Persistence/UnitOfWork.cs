using System;
using UserService.Domain.Interfaces;
using UserService.Infrastructure.Persistence.Repositories;

namespace UserService.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private ApplicationDbContext _db;
    public IUserRepository Users { get; private set; }

    public UnitOfWork(ApplicationDbContext db)
    {
        _db = db;
        Users = new UserRepository(_db);
    }

    public async Task<int> SaveAsync()
    {
        return await _db.SaveChangesAsync();
    }
}
