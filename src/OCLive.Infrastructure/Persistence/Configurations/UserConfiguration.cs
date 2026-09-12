using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OCLive.Core.Users;

namespace OCLive.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.ConfigureEntity();

        builder
            .Property(user => user.Username)
            .HasColumnName("username")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(user => user.Email).HasColumnName("email").HasMaxLength(254);

        builder
            .Property(user => user.EmailVerifiedAt)
            .HasColumnName("email_verified_at")
            .HasPrecision(6);

        builder
            .Property(user => user.Status)
            .HasColumnName("status")
            .HasConversion<byte>()
            .HasColumnType("tinyint unsigned")
            .HasDefaultValue(UserStatus.Active)
            .IsRequired();

        builder.Property(user => user.LastLoginAt).HasColumnName("last_login_at").HasPrecision(6);

        builder.HasIndex(user => user.Username).IsUnique().HasDatabaseName("ux_users_username");

        builder.HasIndex(user => user.Email).IsUnique().HasDatabaseName("ux_users_email");

        builder.HasIndex(user => user.Status).HasDatabaseName("ix_users_status");

        builder
            .HasMany(user => user.PasswordCredentials)
            .WithOne(credential => credential.User)
            .HasForeignKey(credential => credential.UserId)
            .HasConstraintName("FK_password_credentials_user")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
