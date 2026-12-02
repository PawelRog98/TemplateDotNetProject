using Microsoft.EntityFrameworkCore;
using TemplateDotNetProject.Domain.Abstractions;

namespace TemplateDotNetProject.Domain.Data;

public class EntitiesBuilderConfiguration
{
    public void Configure(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(ICommonData).IsAssignableFrom(entityType.ClrType))
            {
                continue;
            }

            modelBuilder.Entity(entityType.ClrType)
                .Property(nameof(ICommonData.PublicId))
                .HasDefaultValueSql("gen_random_uuid()");
        }
    }
}
