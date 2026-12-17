
using System;
using Egomet.Application.Abstractions.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Egomet.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configures the Entity Framework Core mapping for
/// <see cref="SessionData"/>.
/// </summary>
public sealed class SessionDataConfiguration
    : IEntityTypeConfiguration<SessionData>
{
    public void Configure(
        EntityTypeBuilder<SessionData> builder)
    {
        builder.ToTable("Sessions");

        builder.HasKey(x => x.SessionId);

        builder.HasIndex(x => x.UserId)
            .HasDatabaseName("IX_Sessions_UserId");

        builder.HasIndex(x => x.RefreshTokenHash)
            .HasDatabaseName("IX_Sessions_RefreshTokenHash")
            .IsUnique();

        builder.HasIndex(x => x.RefreshTokenExpiresAt)
            .HasDatabaseName("IX_Sessions_Expires_at");

        builder.Property(x => x.RefreshTokenHash)
            .IsRequired()
            .IsConcurrencyToken();

        builder.Property(x => x.RefreshTokenExpiresAt)
            .IsRequired();

        builder.Property(x => x.SessionId)
            .IsRequired();

        builder.Property(x => x.Timestamp)
            .IsRequired();

        builder.Property(x => x.UserId)
            .IsRequired();
    }
}