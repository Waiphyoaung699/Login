using Microsoft.EntityFrameworkCore;

namespace Login.Database.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<EncryptionKey> EncryptionKeys { get; set; }

    public virtual DbSet<JwtSession> JwtSessions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EncryptionKey>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Encrypti__3214EC0761311B4D");

            entity.HasIndex(e => e.SessionId, "IX_EncryptionKeys_SessionId");

            entity.HasIndex(e => e.UserId, "IX_EncryptionKeys_UserId");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EncryptionKey1)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("EncryptionKey");
            entity.Property(e => e.ExpiresAt).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Iv)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("IV");
            entity.Property(e => e.JwtTokenHash)
                .HasMaxLength(512)
                .IsUnicode(false);
            entity.Property(e => e.KeyType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.SessionId)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.User).WithMany(p => p.EncryptionKeys)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_EncryptionKeys_Users");
        });

        modelBuilder.Entity<JwtSession>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__JwtSessi__3214EC0754E67517");

            entity.HasIndex(e => e.UserId, "IX_JwtSessions_UserId");

            entity.Property(e => e.ExpiresAt).HasColumnType("datetime");
            entity.Property(e => e.IssuedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.JwtToken).IsUnicode(false);

            entity.HasOne(d => d.EncryptionKey).WithMany(p => p.JwtSessions)
                .HasForeignKey(d => d.EncryptionKeyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JwtSessions_EncryptionKeys");

            entity.HasOne(d => d.User).WithMany(p => p.JwtSessions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JwtSessions_Users");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC0717C6EEF7");

            entity.HasIndex(e => e.Email, "IX_Users_Email");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D105347987CEBB").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(512)
                .IsUnicode(false);
            entity.Property(e => e.ProfileImage)
                .HasMaxLength(512)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
