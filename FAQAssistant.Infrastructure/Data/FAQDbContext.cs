using FAQAssistant.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace FAQAssistant.Infrastructure.Data
{
    public class FAQDbContext : DbContext
    {
        public FAQDbContext(DbContextOptions<FAQDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Tag> Tags { get; set; } = null!;
        public DbSet<FAQ> FAQs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(255);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.IsActive).HasDefaultValue(true);

                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Category configuration
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Categories");
                entity.HasKey(e => e.CategoryId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.IsActive).HasDefaultValue(true);

                entity.HasIndex(e => e.Name).IsUnique();
            });

            // Tag configuration
            modelBuilder.Entity<Tag>(entity =>
            {
                entity.ToTable("Tags");
                entity.HasKey(e => e.TagId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.IsActive).HasDefaultValue(true);

                entity.HasIndex(e => e.Name).IsUnique();
            });

            // FAQ configuration
            modelBuilder.Entity<FAQ>(entity =>
            {
                entity.ToTable("FAQs");
                entity.HasKey(e => e.FaqId);
                entity.Property(e => e.Question).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Answer).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.ViewCount).HasDefaultValue(0);
                entity.Property(e => e.HelpfulCount).HasDefaultValue(0);
                entity.Property(e => e.NotHelpfulCount).HasDefaultValue(0);
                entity.Property(e => e.IsPublished).HasDefaultValue(true);
                entity.Property(e => e.IsActive).HasDefaultValue(true);

                // Relationships
                entity.HasOne(e => e.Category)
                    .WithMany(c => c.FAQs)
                    .HasForeignKey(e => e.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.CreatedBy)
                    .WithMany(u => u.CreatedFAQs)
                    .HasForeignKey(e => e.CreatedByUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.UpdatedBy)
                    .WithMany(u => u.UpdatedFAQs)
                    .HasForeignKey(e => e.UpdatedByUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Many-to-Many relationship with Tags
                entity.HasMany(e => e.Tags)
                    .WithMany(t => t.FAQs)
                    .UsingEntity<Dictionary<string, object>>(
                        "FAQTags",
                        j => j.HasOne<Tag>().WithMany().HasForeignKey("TagId").OnDelete(DeleteBehavior.Cascade),
                        j => j.HasOne<FAQ>().WithMany().HasForeignKey("FaqId").OnDelete(DeleteBehavior.Cascade),
                        j =>
                        {
                            j.ToTable("FAQTags");
                            j.HasKey("FaqId", "TagId");
                            j.Property<DateTime>("CreatedAt").HasDefaultValueSql("GETUTCDATE()");
                        });

                // Indexes
                entity.HasIndex(e => e.CategoryId);
                entity.HasIndex(e => e.CreatedByUserId);
                entity.HasIndex(e => e.UpdatedByUserId);
                entity.HasIndex(e => new { e.IsPublished, e.IsActive });
            });
        }

        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                if (entry.Entity is User user)
                    user.UpdatedAt = DateTime.UtcNow;
                else if (entry.Entity is Category category)
                    category.UpdatedAt = DateTime.UtcNow;
                else if (entry.Entity is FAQ faq)
                    faq.UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}
