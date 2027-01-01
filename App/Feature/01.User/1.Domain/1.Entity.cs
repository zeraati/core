using Common.Entity;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Domain;
public partial class User : BaseEntity
{
    private User() { }
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string Mobile { get; set; } = null!;
    public byte[] PasswordHash { get; private set; } = null!;

    public int FailedLoginAttempts { get; private set; }
    public DateTimeOffset? LastFailedLoginAt { get; private set; }
    public DateTimeOffset? LockoutEnd { get; private set; }
}

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(x => x.Mobile).HasMaxLength(20);
        builder.HasIndex(x => x.Mobile).IsUnique();

        builder.Property(x => x.PasswordHash).HasMaxLength(32);

        builder.Property(x => x.FailedLoginAttempts).IsConcurrencyToken();
        builder.Property(x => x.LastFailedLoginAt).IsConcurrencyToken();
        builder.Property(x => x.LockoutEnd).IsConcurrencyToken();
    }
}
