using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prost.Api.Domain.Entities;
using Prost.Api.Domain.Primitives;

namespace Prost.Api.Data.Configurations;

internal sealed class TokenFamilyConfiguration :
    IEntityTypeConfiguration<TokenFamily>
{
    public void Configure(EntityTypeBuilder<TokenFamily> builder)
    {
        builder.HasKey(t => t.Id);

        builder
            .Property(t => t.Id)
            .HasConversion(
                id => id.Value,
                value => Id<TokenFamily>.From(value))
            .ValueGeneratedNever();

        builder
            .Property(t => t.AccountId)
            .HasConversion(
                id => id.Value,
                value => Id<Account>.From(value));

        builder.HasOne(t => t.Account)
            .WithMany(a => a.TokenFamilies)
            .HasForeignKey(t => t.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .Property(t => t.RowVersion)
            .IsRowVersion();
    }
}
