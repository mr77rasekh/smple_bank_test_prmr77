using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleBank.Domain.Entities;

namespace SimpleBank.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).UseIdentityByDefaultColumn();
        builder.Property(e => e.Username).IsRequired().HasMaxLength(-1);
        builder.Property(e => e.Password).IsRequired().HasMaxLength(-1);
        builder.Property(e => e.CreatedAt).IsRequired();

        builder.HasOne(e => e.Account)
            .WithOne(e => e.Owner)
            .HasForeignKey<Account>(e => e.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
