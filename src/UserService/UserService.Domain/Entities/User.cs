using System;
using UserService.Domain.ValueObjects;
namespace UserService.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email{ get; set; }
    public string DocumentNumber { get; set; }
    public string PasswordHash { get; set; }
    public string PasswordSalt { get; set; }
    public DateTime CreatedAt { get; set; }

    public Address Address{ get; set; }

    public User(){}

    public User(string name, string email, string documentNumber, string passwordHash, string passwordSalt, Address address)
    {
        Id = Guid.NewGuid();
        Name = name;
        Email = email;
        DocumentNumber = documentNumber;
        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;
        Address = address;
        CreatedAt = DateTime.UtcNow;
    }
}
