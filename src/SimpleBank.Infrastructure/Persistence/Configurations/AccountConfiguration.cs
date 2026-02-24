using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleBank.Domain.Entities;

namespace SimpleBank.Infrastructure.Persistence.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("accounts");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).UseIdentityByDefaultColumn();
        builder.Property(e => e.OwnerId).IsRequired();
        builder.Property(e => e.CardNumber).IsRequired().HasMaxLength(12);
        builder.Property(e => e.Balance).IsRequired();
        builder.Property(e => e.Currency).IsRequired();
        builder.Property(e => e.CreatedAt).IsRequired();

        builder.HasIndex(e => e.CardNumber).IsUnique();
        builder.HasIndex(e => e.OwnerId).IsUnique();

        builder.HasMany(e => e.Entries)
            .WithOne(e => e.Account)
            .HasForeignKey(e => e.AccountId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(e => e.TransfersFrom)
            .WithOne(e => e.FromAccount)
            .HasForeignKey(e => e.FromAccountId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(e => e.TransfersTo)
            .WithOne(e => e.ToAccount)
            .HasForeignKey(e => e.ToAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
