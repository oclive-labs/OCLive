using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OCLive.Core.Users;

namespace OCLive.Infrastructure.Persistence.Configurations;

public sealed class PasswordCredentialConfiguration : IEntityTypeConfiguration<PasswordCredential>
{
    public void Configure(EntityTypeBuilder<PasswordCredential> builder)
    {
        builder.ToTable("password_credentials");
        builder.ConfigureEntity();

        builder
            .Property(credential => credential.UserId)
            .HasColumnName("user_id")
            .HasColumnType("binary(16)")
            .HasConversion(UuidBinaryConverter.Instance)
            .IsRequired();

        builder
            .Property(credential => credential.PasswordHash)
            .HasColumnName("password_hash")
            .HasMaxLength(512)
            .IsRequired();

        builder
            .Property(credential => credential.PasswordChangedAt)
            .HasColumnName("password_changed_at")
            .HasPrecision(6)
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)")
            .ValueGeneratedOnAdd()
            .IsRequired();

        builder
            .Property(credential => credential.MustChangePassword)
            .HasColumnName("must_change_password")
            .HasColumnType("boolean")
            .HasDefaultValue(false)
            .IsRequired();

        builder
            .Property(credential => credential.IsCurrent)
            .HasColumnName("is_current")
            .HasColumnType("boolean")
            .HasDefaultValue(true)
            .IsRequired();

        builder
            .HasIndex(credential => new { credential.UserId, credential.IsCurrent })
            .HasDatabaseName("ix_password_credentials_user_current");
    }
}
