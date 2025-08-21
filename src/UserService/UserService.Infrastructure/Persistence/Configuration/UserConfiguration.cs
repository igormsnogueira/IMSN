using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserService.Domain.Entities;

namespace UserService.Infrastructure.Persistence.Configuration;

public class UserConfiguration: IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(x => x.Id);

        builder.Property(e => e.Name).IsRequired().HasMaxLength(150);
        builder.Property(e => e.Email).IsRequired().HasMaxLength(150);
        builder.Property(e => e.DocumentNumber).IsRequired().HasMaxLength(150);
        builder.Property(e => e.PasswordHash).IsRequired().HasMaxLength(500);
        builder.Property(e => e.PasswordSalt).IsRequired().HasMaxLength(300);
        builder.Property(e => e.CreatedAt).IsRequired();

        builder.OwnsOne(u => u.Address, a =>
        {
            a.Property(p => p.Street).HasColumnName("Address_Street");
            a.Property(p => p.Number).HasColumnName("Address_Number");
            a.Property(p => p.City).HasColumnName("Address_City");
            a.Property(p => p.Country).HasColumnName("Address_Country");
            a.Property(p => p.PostalCode).HasColumnName("Address_PostalCode");
        });
    }
}
