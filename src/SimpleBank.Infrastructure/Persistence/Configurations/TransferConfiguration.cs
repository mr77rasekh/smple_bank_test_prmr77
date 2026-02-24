using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleBank.Domain.Entities;

namespace SimpleBank.Infrastructure.Persistence.Configurations;

public class TransferConfiguration : IEntityTypeConfiguration<Transfer>
{
    public void Configure(EntityTypeBuilder<Transfer> builder)
    {
        builder.ToTable("transfers");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).UseIdentityByDefaultColumn();
        builder.Property(e => e.FromAccountId).IsRequired();
        builder.Property(e => e.ToAccountId).IsRequired();
        builder.Property(e => e.Amount).IsRequired();
        builder.Property(e => e.Status).IsRequired().HasConversion<int>();
        builder.Property(e => e.CreatedAt).IsRequired();
    }
}
