using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OCLive.Core.Common;

namespace OCLive.Infrastructure.Persistence.Configurations;

internal static class EntityConfigurationExtensions
{
    public static void ConfigureEntity<TEntity>(
        this EntityTypeBuilder<TEntity> builder,
        string idColumnName = "id"
    )
        where TEntity : Entity
    {
        builder.HasKey(entity => entity.Id);

        builder
            .Property(entity => entity.Id)
            .HasColumnName(idColumnName)
            .HasColumnType("binary(16)")
            .HasConversion(UuidBinaryConverter.Instance)
            .ValueGeneratedNever();

        builder
            .Property(entity => entity.CreatedAt)
            .HasColumnName("created_at")
            .HasPrecision(6)
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)")
            .ValueGeneratedOnAdd()
            .IsRequired();

        builder
            .Property(entity => entity.UpdatedAt)
            .HasColumnName("updated_at")
            .HasPrecision(6)
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)")
            .ValueGeneratedOnAddOrUpdate()
            .IsRequired();
    }
}
