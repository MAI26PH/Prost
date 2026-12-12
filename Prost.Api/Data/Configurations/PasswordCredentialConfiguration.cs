using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prost.Api.Domain.Entities;
using Prost.Api.Domain.Primitives;

namespace Prost.Api.Data.Configurations;

internal sealed class PasswordCredentialConfiguration :
    IEntityTypeConfiguration<PasswordCredential>
{
    public void Configure(EntityTypeBuilder<PasswordCredential> builder)
    {
        builder.HasKey(p => p.Id);

        builder
            .Property(p => p.Id)
            .HasConversion(
                id => id.Value,
                value => Id<PasswordCredential>.From(value))
            .ValueGeneratedNever();

        builder
            .Property(p => p.AccountId)
            .HasConversion(
                id => id.Value,
                value => Id<Account>.From(value));

        builder
            .Property(p => p.PasswordHash)
            .HasMaxLength(256)
            .IsRequired();

        builder
            .HasOne(p => p.Account)
            .WithOne(a => a.PasswordCredential)
            .HasForeignKey<PasswordCredential>(p => p.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .Property(p => p.RowVersion)
            .IsRowVersion();
    }
}
