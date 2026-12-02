using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TemplateDotNetProject.Domain.Entities.Configurations;

public class AuthTokenConfiguration : IEntityTypeConfiguration<AuthToken>
{
    public void Configure(EntityTypeBuilder<AuthToken> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TokenHash).IsRequired().HasMaxLength(64);
        builder.HasIndex(x => x.TokenHash).IsUnique();
        builder.Property(x => x.Type).HasConversion<string>().HasMaxLength(32);
        builder.HasIndex(x => new { x.UserId, x.Type, x.ConsumedAtUtc });
        builder.HasIndex(x => x.ExpiresAtUtc);
        builder.HasOne(x => x.User)
            .WithMany(x => x.AuthTokens)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
