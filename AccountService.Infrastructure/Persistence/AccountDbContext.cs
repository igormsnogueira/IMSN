using AccountService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AccountService.Infrastructure.Persistence
{
    public class AccountDbContext : DbContext
    {
        public DbSet<Account> Accounts { get; set; }
        public AccountDbContext(DbContextOptions<AccountDbContext> options): base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasKey(e=> e.Id);
                entity.Property(e => e.OwnerName).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Balance).IsRequired();
            });
        }
    }
}
