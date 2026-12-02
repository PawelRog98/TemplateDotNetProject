using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TemplateDotNetProject.Domain.Entities.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Email).IsRequired().HasMaxLength(512);
        builder.HasIndex(x => x.Email).IsUnique();
        builder.HasIndex(x => x.PublicId).IsUnique();
        builder.Property(x => x.PublicNick).IsRequired().HasMaxLength(512);
        builder.HasIndex(x => x.PublicNick).IsUnique();
        builder.Property(x => x.FirstName).IsRequired().HasMaxLength(512);
        builder.Property(x => x.LastName).IsRequired().HasMaxLength(512);
        builder.Property(x => x.PasswordHash).IsRequired().HasMaxLength(4096);

        builder.HasOne(x => x.Role)
            .WithMany(x => x.Users)
            .HasForeignKey(x => x.RoleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
