using AuthServer.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthServer.Data
{
    public class AuthDbContext : DbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options) { }

        // ─── DbSets ───────────────────────────────────────────────────────────
        public DbSet<AuthUser> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<UserAppAccess> UserAppAccess { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ─── AuthUser ─────────────────────────────────────────────────────
            modelBuilder.Entity<AuthUser>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(u => u.UserId);

                entity.Property(u => u.Username).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(200);
                entity.Property(u => u.Password).IsRequired().HasMaxLength(255);
                entity.Property(u => u.Role).HasMaxLength(50).HasDefaultValue("User");
                entity.Property(u => u.ExternalId).HasMaxLength(100);
                entity.Property(u => u.IsActive).HasDefaultValue(true);
                entity.Property(u => u.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

                // Unique index on Email
                entity.HasIndex(u => u.Email)
                    .IsUnique()
                    .HasDatabaseName("IX_Users_Email");
            });

            // ─── RefreshToken ─────────────────────────────────────────────────
            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.ToTable("RefreshTokens");
                entity.HasKey(rt => rt.Id);

                entity.Property(rt => rt.Token).IsRequired().HasMaxLength(500);
                entity.Property(rt => rt.AppSource).IsRequired().HasMaxLength(50);
                entity.Property(rt => rt.IsRevoked).HasDefaultValue(false);
                entity.Property(rt => rt.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

                entity.HasIndex(rt => rt.Token)
                    .HasDatabaseName("IX_RefreshTokens_Token");

                entity.HasIndex(rt => rt.UserId)
                    .HasDatabaseName("IX_RefreshTokens_UserId");

                // Cascade delete when user is deleted
                entity.HasOne(rt => rt.User)
                    .WithMany(u => u.RefreshTokens)
                    .HasForeignKey(rt => rt.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ─── UserAppAccess ────────────────────────────────────────────────
            modelBuilder.Entity<UserAppAccess>(entity =>
            {
                entity.ToTable("UserAppAccess");
                entity.HasKey(a => a.Id);

                entity.Property(a => a.AppName).IsRequired().HasMaxLength(50);
                entity.Property(a => a.Role).IsRequired().HasMaxLength(50);

                // One role per user per app (composite unique index)
                entity.HasIndex(a => new { a.UserId, a.AppName })
                    .IsUnique()
                    .HasDatabaseName("IX_UserAppAccess_UserApp");

                entity.HasOne(a => a.User)
                    .WithMany(u => u.AppAccess)
                    .HasForeignKey(a => a.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}